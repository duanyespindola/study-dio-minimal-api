using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MinimalApi.Home
{
public struct HomeView
{
    public string Swagger { get; }

    public HomeView(string host)
    {
        Swagger = $"{host}/swagger";
    }
}
}