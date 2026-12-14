using System.Collections.Generic;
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

		public static int MaxWarpIndex(Vessel v) =>
			TimeWarp.WarpMode == TimeWarp.Modes.LOW
				? TimeWarp.fetch.physicsWarpRates.Length - 1
				// Pose au sol, KSP1 autorise tous les niveaux; en vol la limite depend de l'altitude
				: v.LandedOrSplashed ? TimeWarp.fetch.warpRates.Length - 1
				: TimeWarp.fetch.GetMaxRateForAltitude(v.altitude, v.mainBody);
	}
}
