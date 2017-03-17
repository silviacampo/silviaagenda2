using CoreMVCAgenda.Models;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreMVCAgenda.TagHelpers
{
    public class PagerTagHelper: TagHelper
    {
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public string PageUrl { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
           string links = string.Empty;
            links += "Pages: ";
            for (int i = 1; i <= TotalPages; i++)
            {
                string classAttribute = string.Empty;
                if (i == CurrentPage)
                        classAttribute = "class=\"selected\"";

                string hrefAttribute = "href=\"" + PageUrl.Replace("-1", i.ToString()) + "\"";

                string tag = $@"<a {classAttribute} {hrefAttribute}>{i}</a>";
                links += tag + " | ";
            }
            char[] charsToTrim = { '|', ' ' };

            output.TagName = "div";
            output.Attributes.SetAttribute("class", "pager");
            output.Content.SetHtmlContent(links.TrimEnd(charsToTrim));            
        }
    }
}
