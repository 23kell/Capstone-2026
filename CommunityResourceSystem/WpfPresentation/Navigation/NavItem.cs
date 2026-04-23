// <Summary>
// Creator: Edward McKeown
// Created: 04/2026
// Summary: Lightweight data models for the dynamic nav bar.
//          NavItem represents a single top-level nav button.
//          NavChild represents one entry in a button's dropdown ContextMenu.
//          OnClick is null on a NavItem when the button opens a dropdown (Children.Any()).
//          IsSeparator on a NavChild renders a Separator in the ContextMenu.
// Last Updated By: Edward McKeown
// Last Updated: 04/2026
// What Was Changed: Initial Creation.
// </Summary>

namespace WpfPresentation.Navigation
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/2026
    /// Summary: Represents a single top-level navigation button in the dynamic nav bar.
    ///          If Children is non-empty, OnClick should be null — the button opens a
    ///          ContextMenu instead of navigating directly.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class NavItem
    {
        public string Label { get; set; }
        public string Emoji { get; set; }
        public Action OnClick { get; set; }   // null → button opens dropdown
        public List<NavChild> Children { get; set; } = new();
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/2026
    /// Summary: Represents one entry in a NavItem's dropdown ContextMenu.
    ///          Set IsSeparator = true to render a visual separator line instead
    ///          of a clickable menu item. Label and OnClick are ignored when
    ///          IsSeparator is true.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class NavChild
    {
        public string Label { get; set; }
        public string Emoji { get; set; }
        public Action OnClick { get; set; }
        public bool IsSeparator { get; set; }
    }
}
