using System;
using System.Collections.Generic;
using KSP.UI.Screens;
using KSP.UI.Screens.Flight;

namespace Ksp1StreamDeck
{
	/// <summary>
	/// Lit le jeu et produit la telemetrie au format du protocole. Chaque champ est lu isolement:
	/// une lecture qui echoue donne la valeur par defaut et n'est journalisee qu'une fois.
	/// </summary>
	public sealed class GameBridge
	{
		private readonly Action<string> _log;
		private readonly HashSet<string> _failed = new HashSet<string>();

		public GameBridge(Action<string> log) { _log = log; }

		/// <summary>Etat du vaisseau actif, ou null hors vol.</summary>
		public Dictionary<string, object> ReadTelemetry()
		{
			if (!HighLogic.LoadedSceneIsFlight || !FlightGlobals.ready) return null;
			Vessel v = FlightGlobals.ActiveVessel;
			if (v == null) return null;

			bool hasOrbit = Safe("hasOrbit", () =>
				v.situation != Vessel.Situations.PRELAUNCH && v.situation != Vessel.Situations.LANDED && v.situation != Vessel.Situations.SPLASHED, false);

			// Etage courant de KSP1 = nombre d'etages qui restent a declencher
			int stageCount = Safe("stageCount", () => StageManager.CurrentStage, 0);

			ManeuverNode node = Safe<ManeuverNode>("node", () => Game.NextNode(v), null);

			Resource(v, "ElectricCharge", out double ec, out double ecMax, out _);
			Resource(v, "MonoPropellant", out double mp, out double mpMax, out float mpDensity);

			// Science: allumee quand des resultats sont a bord; utilisable s'il y a un module ou des resultats
			double fuel = 0, fuelMax = 0;
			Safe("fuel", () => { Fuel(v, out fuel, out fuelMax); return true; }, false);

			string science = Safe("science", () => Game.HasScienceData(v) ? "research" : "", "");
			string scienceHere = Safe("scienceHere", () => science.Length > 0 || Game.HasExperimentModule(v) ? "research" : "", "");
			string resourcesOpen = Safe("resourcesApp", () => Game.IsOpen(ResourceDisplay.Instance) ? "resources" : "", "");
			string contractsOpen = Safe("contractsApp", () => Game.IsOpen(ContractsApp.Instance) ? "missions" : "", "");
			string appsOn = Join(science, contractsOpen, resourcesOpen);
			string appsAvailable = Join(scienceHere,
				Safe("contractsHere", () => ContractsApp.Instance != null ? "missions" : "", ""),
				Safe("resourcesHere", () => ResourceDisplay.Instance != null ? "resources" : "", ""));

			return new Dictionary<string, object>
			{
				["game"] = "ksp1",
				["vessel"] = Safe("name", () => v.vesselName, ""),
				["situation"] = Safe("situation", () => Situation(v.situation), ""),
				["altitude"] = Safe("altSea", () => v.altitude, 0.0),
				["altitudeSurface"] = Safe("altSurf", () => v.radarAltitude, 0.0),
				["altitudeSeaLevel"] = Safe("altSea", () => v.altitude, 0.0),
				// Meme choix que l'altimetre du jeu (au-dessus du sol ou du niveau de la mer)
				["altitudeMode"] = Safe("altMode", () => AltitudeTumbler.Instance.CurrentMode.ToString().Contains("AGL") ? "surface" : "orbit", "orbit"),
				["onPad"] = Safe("landed", () => v.LandedOrSplashed, false),
				["paused"] = Safe("paused", () => FlightDriver.Pause, false),
				["speedSurface"] = Safe("srfSpeed", () => v.srfSpeed, 0.0),
				["speedOrbital"] = Safe("orbSpeed", () => v.obt_speed, 0.0),
				["speedMode"] = Safe("speedMode", () => FlightGlobals.speedDisplayMode.ToString().ToLowerInvariant(), "surface"),
				["speed"] = Safe("speed", () =>
				{
					switch (FlightGlobals.speedDisplayMode)
					{
						case FlightGlobals.SpeedDisplayModes.Surface: return v.srfSpeed;
						case FlightGlobals.SpeedDisplayModes.Target: return FlightGlobals.ship_tgtSpeed;
						default: return v.obt_speed;
					}
				}, 0.0),
				["heading"] = Safe("heading", () => (double)FlightGlobals.ship_heading, 0.0),
				["stageCount"] = stageCount,
				["stageReady"] = stageCount > 0,
				["apoapsis"] = hasOrbit ? Safe<object>("ap", () => v.orbit.ApA, null) : null,
				["periapsis"] = hasOrbit ? Safe<object>("pe", () => v.orbit.PeA, null) : null,
				["timeToApoapsis"] = Safe("tAp", () => v.orbit.timeToAp, 0.0),
				["timeToPeriapsis"] = Safe("tPe", () => v.orbit.timeToPe, 0.0),
				["deltaV"] = Safe("dv", () => v.VesselDeltaV.TotalDeltaVActual, 0.0),
				["fuelPct"] = fuelMax > 0 ? fuel / fuelMax : 0,
				["fuel"] = fuel,
				["fuelMax"] = fuelMax,
				["throttle"] = Safe("throttle", () => (double)FlightInputHandler.state.mainThrottle, 0.0),
				["ec"] = ec,
				["ecMax"] = ecMax,
				// Le plugin affiche le monopropergol en tonnes
				["mp"] = mp * mpDensity,
				["mpMax"] = mpMax * mpDensity,
				["sas"] = Safe("sas", () => v.ActionGroups[KSPActionGroup.SAS], false),
				["sasMode"] = Safe("sasMode", () => v.Autopilot.Mode.ToString(), ""),
				["sasAvailable"] = Safe("sasAvailable", () =>
				{
					var ok = new List<string>();
					foreach (string name in GameCommands.SasModes)
						if (v.Autopilot.CanSetMode((VesselAutopilot.AutopilotMode)Enum.Parse(typeof(VesselAutopilot.AutopilotMode), name))) ok.Add(name);
					return string.Join(",", ok.ToArray());
				}, ""),
				["rcs"] = Safe("rcs", () => v.ActionGroups[KSPActionGroup.RCS], false),
				["gear"] = Safe("gear", () => v.ActionGroups[KSPActionGroup.Gear], false),
				["lights"] = Safe("lights", () => v.ActionGroups[KSPActionGroup.Light], false),
				["timeWarp"] = Safe("warp", () => Math.Round((double)TimeWarp.CurrentRate), 1.0),
				["timeWarpIndex"] = Safe("warpIndex", () => TimeWarp.CurrentRateIndex, 0),
				["timeWarpLevels"] = Safe("warpLevels", () => Game.WarpRates().Length, 8),
				["timeWarpMax"] = Safe("warpMax", () => Game.MaxWarpIndex(v), 0),
				["hasTarget"] = Safe("hasTarget", () => v.targetObject != null, false),
				["view"] = Safe("view", () => MapView.MapIsEnabled ? "map" : "flight", "flight"),
				["groups"] = Safe("groups", () =>
				{
					var on = new List<string>();
					for (int i = 1; i <= 10; i++)
						if (v.ActionGroups[Game.CustomGroup(i)]) on.Add(i.ToString());
					return string.Join(",", on.ToArray());
				}, ""),
				["apps"] = appsOn,
				["appsAvailable"] = appsAvailable,
				["hasNode"] = node != null,
				["nodeTime"] = node == null ? 0.0 : Safe("nodeTime", () => node.UT - Planetarium.GetUniversalTime(), 0.0),
				["nodeDv"] = node == null ? 0.0 : Safe("nodeDv", () => node.GetBurnVector(v.orbit).magnitude, 0.0),
			};
		}

		private static string Join(params string[] names)
		{
			var list = new List<string>();
			foreach (string n in names) if (n.Length > 0) list.Add(n);
			return string.Join(",", list.ToArray());
		}

		private static string Situation(Vessel.Situations s)
		{
			switch (s)
			{
				case Vessel.Situations.PRELAUNCH: return "PreLaunch";
				case Vessel.Situations.LANDED: return "Landed";
				case Vessel.Situations.SPLASHED: return "Splashed";
				case Vessel.Situations.FLYING: return "Flying";
				case Vessel.Situations.SUB_ORBITAL: return "SubOrbital";
				case Vessel.Situations.ORBITING: return "Orbiting";
				case Vessel.Situations.ESCAPING: return "Escaping";
				case Vessel.Situations.DOCKED: return "Docked";
				default: return s.ToString();
			}
		}

		private void Resource(Vessel v, string name, out double amount, out double max, out float density)
		{
			amount = 0; max = 0; density = 0;
			try
			{
				PartResourceDefinition def = PartResourceLibrary.Instance.GetDefinition(name);
				density = def.density;
				v.GetConnectedResourceTotals(def.id, out amount, out max);
			}
			catch (Exception e) { Once("resource " + name, e); }
		}

		/// <summary>Ergols consommes par les moteurs du vaisseau: masse restante et capacite, en tonnes.</summary>
		private static void Fuel(Vessel v, out double mass, out double capacity)
		{
			var propellants = new HashSet<int>();
			foreach (Part p in v.parts)
				foreach (ModuleEngines engine in p.FindModulesImplementing<ModuleEngines>())
					foreach (Propellant propellant in engine.propellants)
						if (propellant.name != "ElectricCharge" && propellant.name != "IntakeAir") propellants.Add(propellant.id);

			mass = 0; capacity = 0;
			foreach (Part p in v.parts)
				foreach (PartResource r in p.Resources)
					if (propellants.Contains(r.info.id)) { mass += r.amount * r.info.density; capacity += r.maxAmount * r.info.density; }
		}

		private void Once(string field, Exception e)
		{
			if (_failed.Add(field)) _log("lecture '" + field + "' impossible: " + e.GetType().Name + " " + e.Message);
		}

		private T Safe<T>(string field, Func<T> read, T fallback)
		{
			try { return read(); }
			catch (Exception e) { Once(field, e); return fallback; }
		}
	}
}
