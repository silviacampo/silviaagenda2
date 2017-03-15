using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoreMVCAgenda.HTMLHelpers
{
    public static class LinkExtensions
    {

        private static readonly String SPAN_FORMAT = "<i class=\"{0}\" alt=\"{1}\"></i>";
        private static readonly String A_END = "</a>";
        //<a asp-controller="Locations" asp-action="Index"> <i class="fa fa-hand-o-left" alt="Back to List"></i></a>
        public static HtmlString FontAwesomeActionLink(this HtmlHelper htmlHelper, string linkText, string actionName, object routeValues, String iconName, object htmlAttributes = null)
        {
            var linkMarkup = htmlHelper.ActionLink(" ", actionName, routeValues, htmlAttributes).ToString();
            if (!linkMarkup.EndsWith(A_END))
                throw new ArgumentException();

            var iconMarkup = String.Format(SPAN_FORMAT, iconName, linkText);
            return new HtmlString(linkMarkup.Insert(linkMarkup.Length - A_END.Length, iconMarkup));
        }

    }
}
