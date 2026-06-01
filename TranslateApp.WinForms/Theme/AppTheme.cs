namespace TranslateApp.WinForms.Theme;

public enum ThemeMode { Light, Dark }

public static class AppTheme
{
    public static ThemeMode Current { get; private set; } = ThemeMode.Light;

    // Light
    private static readonly Color LightBackground   = Color.FromArgb(245, 246, 250);
    private static readonly Color LightSurface      = Color.White;
    private static readonly Color LightAccent       = Color.FromArgb(66, 133, 244);
    private static readonly Color LightText         = Color.FromArgb(30, 30, 30);
    private static readonly Color LightSubText      = Color.FromArgb(100, 100, 100);
    private static readonly Color LightBorder       = Color.FromArgb(218, 220, 224);
    private static readonly Color LightButtonText   = Color.White;

    // Dark
    private static readonly Color DarkBackground    = Color.FromArgb(18, 18, 30);
    private static readonly Color DarkSurface       = Color.FromArgb(30, 30, 50);
    private static readonly Color DarkAccent        = Color.FromArgb(124, 77, 255);
    private static readonly Color DarkText          = Color.FromArgb(230, 230, 240);
    private static readonly Color DarkSubText       = Color.FromArgb(150, 150, 170);
    private static readonly Color DarkBorder        = Color.FromArgb(60, 60, 85);
    private static readonly Color DarkButtonText    = Color.White;

    public static Color Background  => Current == ThemeMode.Light ? LightBackground  : DarkBackground;
    public static Color Surface     => Current == ThemeMode.Light ? LightSurface     : DarkSurface;
    public static Color Accent      => Current == ThemeMode.Light ? LightAccent      : DarkAccent;
    public static Color TextColor   => Current == ThemeMode.Light ? LightText        : DarkText;
    public static Color SubText     => Current == ThemeMode.Light ? LightSubText     : DarkSubText;
    public static Color Border      => Current == ThemeMode.Light ? LightBorder      : DarkBorder;
    public static Color ButtonText  => Current == ThemeMode.Light ? LightButtonText  : DarkButtonText;

    public static void Toggle()
    {
        Current = Current == ThemeMode.Light ? ThemeMode.Dark : ThemeMode.Light;
    }
}
