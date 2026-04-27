using System;
using System.Reflection;
using System.Windows;
using OpenSilver.Theming;

namespace OpenSilver.Themes.Wpf;

public class WpfTheme : Theme
{
    private readonly ResourceDictionary _shared;

    public WpfTheme()
    {
        _shared = new ResourceDictionary();
        Application.LoadComponent(_shared, new Uri("/OpenSilver.Themes.Wpf;component/Styles/Styles.xaml", UriKind.Relative));
        Resources.MergedDictionaries.Add(_shared);
    }

    protected override ResourceDictionary GenerateResources(Assembly assembly)
    {
        string assemblyName = assembly.GetName().Name;

        if (IsSupportedAssembly(assemblyName))
        {
            return CreateDictionary(assemblyName);
        }

        return null;
    }

    private ResourceDictionary CreateDictionary(string assemblyName)
    {
        var resources = new ResourceDictionary();
        resources.MergedDictionaries.Add(_shared);
        resources.Source = new Uri($"/OpenSilver.Themes.Wpf;component/Themes/{assemblyName}.xaml", UriKind.Relative);
        Application.LoadComponent(resources, resources.Source);
        return resources;
    }

    private static bool IsSupportedAssembly(string assemblyName)
    {
        return assemblyName is
            "OpenSilver" or
            "OpenSilver.Controls" or
            "OpenSilver.Controls.Toolkit" or
            "OpenSilver.Controls.Layout.Toolkit" or
            "OpenSilver.Controls.Data.Input" or
            "OpenSilver.Controls.Input" or
            "OpenSilver.Controls.Input.Toolkit" or
            "OpenSilver.Controls.Data" or
            "OpenSilver.Controls.DataVisualization.Toolkit" or
            "OpenSilver.Controls.Data.DataForm.Toolkit";
    }
}
