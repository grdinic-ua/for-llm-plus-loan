using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using System.Web.Routing;

namespace PlusLoanCreditCheckAuth.Utilities
{
    public static class Extensions
    {
        public static IHtmlString TextAreaAutoSizeFor<TModel, TProperty>(
            this HtmlHelper<TModel> htmlHelper,
            Expression<Func<TModel, TProperty>> expression,
            object htmlAttributes)
        {
            var model = ModelMetadata.FromLambdaExpression(expression, htmlHelper.ViewData).Model;
            var text = model as string ?? string.Empty;
            int width = 85;
            int lines = 1;
            string[] arr = text.Split(new string[] {"\r\n", "\n", "\r"}, StringSplitOptions.None);

            lines = arr.Length;

            var attributes = new RouteValueDictionary(htmlAttributes);
            //attributes["style"] = string.Format("width:{0}em; height:{1}em;", width, lines);
            //attributes["style"] = string.Format("height:{0}em;", lines);
            attributes["rows"] = lines.ToString();
            return htmlHelper.TextAreaFor(expression, attributes);
        }
    }


}