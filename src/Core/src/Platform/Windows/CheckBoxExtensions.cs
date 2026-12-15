using Microsoft.Maui.Graphics;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace Microsoft.Maui.Platform
{
	public static class CheckBoxExtensions
	{
		public static void UpdateIsChecked(this CheckBox platformCheckBox, ICheckBox check)
		{
			platformCheckBox.IsChecked = check.IsChecked;
		}

		public static void UpdateForeground(this CheckBox platformCheckBox, ICheckBox check)
		{
			var tintBrush = check.Foreground?.ToPlatform();

			if (tintBrush == null)
			{
				platformCheckBox.Resources.RemoveKeys(_tintColorResourceKeys);
			}
			else
			{
				platformCheckBox.Resources.SetValueForAllKey(_tintColorResourceKeys, tintBrush);
			}

			// Leave Foreground to the native style: the unchecked content presenter binds to it.
			platformCheckBox.RefreshThemeResources();
		}

		internal static void UpdateBackgroundStateResources(this CheckBox platformCheckBox, Brush? brush)
		{
			var resources = platformCheckBox.Resources;
			if (brush is null)
			{
				if (!resources.ContainsKey(_backgroundResourceKeys[0]))
				{
					return;
				}

				resources.RemoveKeys(_backgroundResourceKeys);
			}
			else
			{
				resources.SetValueForAllKey(_backgroundResourceKeys, brush);
			}

			platformCheckBox.RefreshThemeResources();
		}

		static readonly string[] _backgroundResourceKeys =
		{
			"CheckBoxBackgroundUnchecked",
			"CheckBoxBackgroundUncheckedPointerOver",
			"CheckBoxBackgroundUncheckedPressed",
			"CheckBoxBackgroundUncheckedDisabled",
			"CheckBoxBackgroundChecked",
			"CheckBoxBackgroundCheckedPointerOver",
			"CheckBoxBackgroundCheckedPressed",
			"CheckBoxBackgroundCheckedDisabled",
			"CheckBoxBackgroundIndeterminate",
			"CheckBoxBackgroundIndeterminatePointerOver",
			"CheckBoxBackgroundIndeterminatePressed",
			"CheckBoxBackgroundIndeterminateDisabled",
		};

		// ResourceKeys controlling the stroke and the checked fill color of the CheckBox.
		// https://docs.microsoft.com/en-us/windows/winui/api/microsoft.ui.xaml.controls.checkbox?view=winui-3.0#control-style-and-template
		static readonly string[] _tintColorResourceKeys =
		{
			"CheckBoxCheckBackgroundFillChecked",
			"CheckBoxCheckBackgroundFillCheckedPointerOver",
			"CheckBoxCheckBackgroundFillCheckedPressed",
			"CheckBoxCheckBackgroundFillCheckedDisabled",
			"CheckBoxCheckBackgroundStrokeUnchecked",
			"CheckBoxCheckBackgroundStrokeUncheckedPointerOver",
			"CheckBoxCheckBackgroundStrokeUncheckedPressed",
			"CheckBoxCheckBackgroundStrokeUncheckedDisabled",
			"CheckBoxCheckBackgroundStrokeChecked",
			"CheckBoxCheckBackgroundStrokeCheckedPointerOver",
			"CheckBoxCheckBackgroundStrokeCheckedPressed",
			"CheckBoxCheckBackgroundStrokeCheckedDisabled",
			"CheckBoxCheckBackgroundStrokeIndeterminate",
			"CheckBoxCheckBackgroundStrokeIndeterminatePointerOver",
			"CheckBoxCheckBackgroundStrokeIndeterminatePressed",
			"CheckBoxCheckBackgroundStrokeIndeterminateDisabled",
		};
	}
}