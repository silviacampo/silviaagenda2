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

namespace CoreMVCAgenda.HTMLHelpers
{
    public class PagerTagHelper: TagHelper
    {
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public string PageUrl { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
           HtmlContentBuilder links = new HtmlContentBuilder();
            links.Append("Pages: ");
            for (int i = 1; i <= TotalPages; i++)
            {
                TagBuilder tag = new TagBuilder("a");
                tag.MergeAttribute("href", PageUrl.Replace("-1", i.ToString()));
                //tag.InnerHtml = i.ToString();
                if (i == CurrentPage)
                    tag.AddCssClass("selected");
                links.Append(tag.ToString() + " | ");
            }
            char[] charsToTrim = { '|', ' ' };

            output.TagName = "div";
            output.Attributes.SetAttribute("class", "pager");
            output.Content.SetHtmlContent(links.ToString().TrimEnd(charsToTrim));            
        }
    }
}
