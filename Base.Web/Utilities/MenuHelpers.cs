using Base.Web.Data.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Base.Web.Utilities
{
    public static class MenuHelpers
    {
        public static string MenuActiveClass(this IHtmlHelper htmlHelper, string menu = null, string cssClass = "side-menu--active side-menu--open")
        {
            var currentController = htmlHelper?.ViewContext.RouteData.Values["controller"] as string;

            var claseResultado = "";

            var resultado = ListaMenuControlador()
                .Where(x => x.Menu == menu && x.Controlador == currentController)
                .SingleOrDefault();

            if (resultado != null)
            {
                claseResultado = cssClass;
            }


            return claseResultado;
        }

        public static string OpenMenuClass(this IHtmlHelper htmlHelper, string menu = null, string cssClass = "side-menu__sub-open")
        {
            var currentController = htmlHelper?.ViewContext.RouteData.Values["controller"] as string;

            var claseResultado = "";

            var resultado = ListaMenuControlador()
                .Where(x => x.Menu == menu && x.Controlador == currentController)
                .SingleOrDefault();

            if (resultado != null)
            {
                claseResultado = cssClass;
            }


            return claseResultado;
        }

        public static string ActiveClass(this IHtmlHelper htmlHelper, string controllers = null, string actions = null, string cssClass = "side-menu--active")
        {
            var currentController = htmlHelper?.ViewContext.RouteData.Values["controller"] as string;
            var currentAction = htmlHelper?.ViewContext.RouteData.Values["action"] as string;

            var acceptedControllers = (controllers ?? currentController ?? "").Split(',');
            var acceptedActions = (actions ?? currentAction ?? "").Split(',');

            var resultado = acceptedControllers.Contains(currentController) && acceptedActions.Contains(currentAction)
                ? cssClass
                : "";

            return resultado;
        }

        public static string ActiveClassPga(this IHtmlHelper htmlHelper, string actions = null, string controllers = null, string cssClass = "active")
        {
            var currentController = htmlHelper?.ViewContext.RouteData.Values["controller"] as string;
            var currentAction = htmlHelper?.ViewContext.RouteData.Values["action"] as string;

            var acceptedControllers = (controllers ?? currentController ?? "").Split(',');
            var acceptedActions = (actions ?? currentAction ?? "").Split(',');

            var resultado = acceptedControllers.Contains(currentController) && acceptedActions.Contains(currentAction)
                ? cssClass
                : "";

            return resultado;
        }



        private static List<MenuControladorDto> ListaMenuControlador()
        {
            var lista = new List<MenuControladorDto>() 
            { 
                new MenuControladorDto(){ Menu = "Configuracion", Controlador = "Sistemas"},
                new MenuControladorDto(){ Menu = "Configuracion", Controlador = "Usuarios"},
                new MenuControladorDto(){ Menu = "Configuracion", Controlador = "Roles"},
                
                new MenuControladorDto(){Menu = "Dashboard", Controlador ="Home"},

                new MenuControladorDto(){Menu = "Documentos", Controlador ="TipoDocumentos"},
                new MenuControladorDto(){Menu = "Documentos", Controlador ="Dependencias"},
                new MenuControladorDto(){Menu = "Documentos", Controlador ="Documentos"}


            };

            return lista;
        }
    }
}
