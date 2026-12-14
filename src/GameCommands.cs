using System;
using System.Collections.Generic;
using KSP.UI.Screens;

namespace Ksp1StreamDeck
{
	/// <summary>
	/// Execute les commandes du Stream Deck. A appeler depuis le thread principal d'Unity.
	/// Liste blanche stricte: toute commande inconnue ou mal formee est ignoree et journalisee.
	/// </summary>
	public sealed class GameCommands
	{
		internal static readonly string[] SasModes =
		{
			"StabilityAssist", "Prograde", "Retrograde", "Normal", "Antinormal", "RadialIn", "RadialOut", "Target", "AntiTarget", "Maneuver",
		};

		private readonly Action<string> _log;

		public GameCommands(Action<string> log) { _log = log; }

		public void Execute(string json)
		{
			Dictionary<string, object> o;
			try { o = Json.ReadObject(json); }
			catch { _log("commande illisible ignoree"); return; }

			string cmd = Text(o, "cmd");
			if (cmd == null) return;
			if (!HighLogic.LoadedSceneIsFlight || !FlightGlobals.ready) return;
			Vessel v = FlightGlobals.ActiveVessel;
			if (v == null) { _log(cmd + ": pas de vaisseau actif"); return; }

			try
			{
				switch (cmd)
				{
					case "stage": StageManager.ActivateNextStage(); break;
					case "launch":
						if (!v.LandedOrSplashed) { _log("launch ignore: le vaisseau n'est pas pose"); return; }
						StageManager.ActivateNextStage(); break;
					case "toggle": if (!Toggle(v, Text(o, "name"))) return; break;
					case "throttle": if (!Throttle(o)) return; break;
					case "sas": if (!Sas(v, o)) return; break;
					case "speedMode": if (!SpeedMode(Text(o, "mode"))) return; break;
					case "actionGroup":
						int index = (int)(Number(o, "index") ?? 0);
						if (index < 1 || index > 10) { _log("actionGroup: index hors 1..10"); return; }
						v.ActionGroups.ToggleGroup(Game.CustomGroup(index)); break;
					case "view": View(Text(o, "name")); break;
					case "pause": FlightDriver.SetPause(Flag(o, "value") ?? false, false); break;
					case "warp": Warp(o); break;
					case "node": if (!Node(v, Text(o, "op"))) return; break;
					case "app": if (!App(v, Text(o, "name"))) return; break;
					case "scienceReset": if (!ResetScience(v)) return; break;
					default: _log("commande inconnue ignoree: " + cmd); return;
				}
				_log("commande " + json);
			}
			catch (Exception e) { _log(cmd + ": echec " + e.GetType().Name + " " + e.Message); }
		}

		private static string Text(Dictionary<string, object> o, string key) => o.TryGetValue(key, out object x) ? x as string : null;
		private static double? Number(Dictionary<string, object> o, string key) => o.TryGetValue(key, out object x) && x is double d ? d : (double?)null;
		private static bool? Flag(Dictionary<string, object> o, string key) => o.TryGetValue(key, out object x) && x is bool b ? b : (bool?)null;

		private bool Toggle(Vessel v, string name)
		{
			switch (name)
			{
				case "rcs": v.ActionGroups.ToggleGroup(KSPActionGroup.RCS); return true;
				case "lights": v.ActionGroups.ToggleGroup(KSPActionGroup.Light); return true;
				case "gear": v.ActionGroups.ToggleGroup(KSPActionGroup.Gear); return true;
				default: _log("toggle: '" + name + "' non pris en charge"); return false;
			}
		}

		private bool Throttle(Dictionary<string, object> o)
		{
			double? value = Number(o, "value"), delta = Number(o, "delta");
			if (value == null && delta == null) { _log("throttle: ni value ni delta"); return false; }
			double target = value ?? FlightInputHandler.state.mainThrottle + delta.Value;
			FlightInputHandler.state.mainThrottle = (float)Math.Max(0, Math.Min(1, target));
			return true;
		}

		private bool Sas(Vessel v, Dictionary<string, object> o)
		{
			string name = Text(o, "mode");
			if (name != null)
			{
				if (Array.IndexOf(SasModes, name) < 0) { _log("sas: mode '" + name + "' non pris en charge"); return false; }
				var mode = (VesselAutopilot.AutopilotMode)Enum.Parse(typeof(VesselAutopilot.AutopilotMode), name);
				if (!v.Autopilot.CanSetMode(mode)) { _log("sas: mode " + name + " impossible dans cet etat"); return false; }
				v.ActionGroups.SetGroup(KSPActionGroup.SAS, true);
				v.Autopilot.SetMode(mode);
				return true;
			}
			bool? on = Flag(o, "value");
			if (on == null) { _log("sas: ni mode ni value"); return false; }
			v.ActionGroups.SetGroup(KSPActionGroup.SAS, on.Value);
			return true;
		}

		private bool SpeedMode(string mode)
		{
			switch (mode)
			{
				case "orbit": FlightGlobals.SetSpeedMode(FlightGlobals.SpeedDisplayModes.Orbit); return true;
				case "surface": FlightGlobals.SetSpeedMode(FlightGlobals.SpeedDisplayModes.Surface); return true;
				case "target":
					if (FlightGlobals.fetch.VesselTarget == null) { _log("speedMode: pas de cible"); return false; }
					FlightGlobals.SetSpeedMode(FlightGlobals.SpeedDisplayModes.Target); return true;
				default: _log("speedMode: mode illisible"); return false;
			}
		}

		private static void View(string name)
		{
			if (name == "map" && !MapView.MapIsEnabled) MapView.EnterMapView();
			else if (name == "flight" && MapView.MapIsEnabled) MapView.ExitMapView();
		}

		private static void Warp(Dictionary<string, object> o)
		{
			if (Flag(o, "play") == true || Flag(o, "stop") == true) { TimeWarp.SetRate(0, false); return; }
			double delta = Number(o, "delta") ?? 0;
			if (delta == 0) return;
			if (delta > 0 && FlightDriver.Pause) { FlightDriver.SetPause(false, false); return; }
			// On ne borne pas nous-memes: le jeu applique ses limites (et affiche son message), comme au clavier
			int index = Math.Max(0, Math.Min(Game.WarpRates().Length - 1, TimeWarp.CurrentRateIndex + Math.Sign(delta)));
			TimeWarp.SetRate(index, false);
		}

		private bool Node(Vessel v, string op)
		{
			ManeuverNode first = Game.NextNode(v);
			if (first == null) { _log("node: pas de noeud"); return false; }
			switch (op)
			{
				// On s'arrete une minute avant le noeud
				case "warpTo": TimeWarp.fetch.WarpTo(Math.Max(Planetarium.GetUniversalTime(), first.UT - 60)); return true;
				case "delete":
					foreach (ManeuverNode n in v.patchedConicSolver.maneuverNodes.ToArray()) n.RemoveSelf();
					return true;
				default: _log("node: operation inconnue"); return false;
			}
		}

		/// <summary>
		/// Comme le bouton "Reset" des modules: jette leurs resultats pour pouvoir refaire l'experience.
		/// Les modules hors service (il faut un scientifique) et les donnees deja rangees ailleurs ne sont pas touches.
		/// </summary>
		private bool ResetScience(Vessel v)
		{
			int count = 0;
			foreach (ModuleScienceExperiment experiment in v.FindPartModulesImplementing<ModuleScienceExperiment>())
				if (experiment.Deployed && !experiment.Inoperable) { experiment.ResetExperiment(); count++; }
			if (count == 0) _log("science: rien a remettre a zero");
			return count > 0;
		}

		/// <summary>"research" lance la science du vaisseau; "missions" (contrats) et "resources" ouvrent ou ferment leur fenetre.</summary>
		private bool App(Vessel v, string name)
		{
			UIApp app;
			switch (name)
			{
				case "research":
					var experiments = Game.Experiments(v);
					if (experiments.Count == 0) { _log("science: aucune experience disponible"); return false; }
					foreach (ModuleScienceExperiment experiment in experiments) experiment.DeployExperiment();
					return true;
				case "missions": app = ContractsApp.Instance; break;
				case "resources": app = ResourceDisplay.Instance; break;
				default: _log("app: fenetre inconnue"); return false;
			}
			if (app == null || app.appLauncherButton == null) { _log("app: fenetre indisponible ici"); return false; }
			if (Game.IsOpen(app)) app.appLauncherButton.SetFalse(true);
			else app.appLauncherButton.SetTrue(true);
			return true;
		}
	}
}
