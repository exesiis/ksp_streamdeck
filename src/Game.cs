using System;
using System.Collections.Generic;
using System.Reflection;
using KSP.UI;
using KSP.UI.Screens;
using UniLinq;

namespace Ksp1StreamDeck
{
	/// <summary>Petites operations du jeu partagees par la lecture et les commandes.</summary>
	internal static class Game
	{
		public static KSPActionGroup CustomGroup(int i) =>
			(KSPActionGroup)System.Enum.Parse(typeof(KSPActionGroup), "Custom" + i.ToString("00"));

		public static ManeuverNode NextNode(Vessel v)
		{
			var solver = v.patchedConicSolver; // null tant que la carriere n'a pas debloque les noeuds
			if (solver == null) return null;
			ManeuverNode first = null;
			foreach (ManeuverNode n in solver.maneuverNodes) if (first == null || n.UT < first.UT) first = n;
			return first;
		}

		/// <summary>Experiences du vaisseau qui peuvent encore etre lancees.</summary>
		public static List<ModuleScienceExperiment> Experiments(Vessel v)
		{
			var list = new List<ModuleScienceExperiment>();
			foreach (Part p in v.parts)
				foreach (ModuleScienceExperiment m in p.FindModulesImplementing<ModuleScienceExperiment>())
					if (!m.Deployed && !m.Inoperable) list.Add(m);
			return list;
		}

		/// <summary>Le vaisseau porte au moins un module qui fait des experiences.</summary>
		public static bool HasExperimentModule(Vessel v) => v.FindPartModulesImplementing<ModuleScienceExperiment>().Count > 0;

		/// <summary>Des resultats sont a bord (dans un module d'experience ou un conteneur), pas encore transmis ni jetes.</summary>
		public static bool HasScienceData(Vessel v)
		{
			foreach (IScienceDataContainer container in v.FindPartModulesImplementing<IScienceDataContainer>())
				if (container.GetScienceCount() > 0) return true;
			return false;
		}

		public static bool IsOpen(UIApp app) =>
			app != null && app.appLauncherButton != null && app.appLauncherButton.toggleButton.CurrentState == UIRadioButton.State.True;

		public static float[] WarpRates() =>
			TimeWarp.WarpMode == TimeWarp.Modes.LOW ? TimeWarp.fetch.physicsWarpRates : TimeWarp.fetch.warpRates;

		// La regle du jeu depend d'un reglage (altitude du vaisseau ou periapside de l'orbite): seule sa propre
		// methode, privee, donne le bon resultat. On l'interroge au plus deux fois par seconde.
		private static readonly MethodInfo MaxRails =
			typeof(TimeWarp).GetMethod("getMaxOnRailsRateIdx", BindingFlags.Instance | BindingFlags.NonPublic);
		private static float _maxTime;
		private static int _maxIndex;

		/// <summary>Plus haut niveau de warp que le jeu accepte maintenant (affichage seulement).</summary>
		public static int MaxWarpIndex(Vessel v)
		{
			if (TimeWarp.WarpMode == TimeWarp.Modes.LOW) return TimeWarp.fetch.physicsWarpRates.Length - 1;
			int top = TimeWarp.fetch.warpRates.Length - 1;
			if (v.LandedOrSplashed || MaxRails == null) return top;
			if (UnityEngine.Time.unscaledTime >= _maxTime)
			{
				_maxTime = UnityEngine.Time.unscaledTime + 0.5f;
				var args = new object[] { top, false, null };
				_maxIndex = (int)MaxRails.Invoke(TimeWarp.fetch, args);
			}
			return Math.Max(0, Math.Min(top, _maxIndex));
		}
	}
}
