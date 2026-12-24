namespace RotationSolver.Commands
{
	public static partial class CommandTypeExtensions
	{
		public static string ToStateString(this StateCommandType stateType)
		{
			return stateType == StateCommandType.Auto || stateType == StateCommandType.TargetOnly
				? $"{StateName(stateType)} ({DataCenter.TargetingType.GetDescription()})"
				: StateName(stateType);
		}

		public static string ToSpecialString(this SpecialCommandType specialType)
		{
			return specialType switch
			{
				SpecialCommandType.EndSpecial => Loc.Text("End"),
				SpecialCommandType.HealArea => Loc.Text("Heal AoE"),
				SpecialCommandType.HealSingle => Loc.Text("Heal ST"),
				SpecialCommandType.DefenseArea => Loc.Text("Def AoE"),
				SpecialCommandType.DefenseSingle => Loc.Text("Def ST"),
				SpecialCommandType.DispelStancePositional => Loc.Text("Dispel"),
				SpecialCommandType.RaiseShirk => Loc.Text("Raise"),
				SpecialCommandType.MoveForward => Loc.Text("Forward"),
				SpecialCommandType.MoveBack => Loc.Text("Back"),
				SpecialCommandType.AntiKnockback => Loc.Text("Anti-KB"),
				SpecialCommandType.Burst => Loc.Text("Burst"),
				SpecialCommandType.Speed => Loc.Text("Speed"),
				SpecialCommandType.NoCasting => Loc.Text("No cast"),
				SpecialCommandType.LimitBreak => Loc.Text("Limit Break"),
				SpecialCommandType.Intercepting => Loc.Text("Intercepting"),
				_ => specialType.ToString(),
			};
		}
	}
}