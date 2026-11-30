using System.Net;
using System.Text;
using AkmCRM.Application.Common;

namespace AkmCRM.Infrastructure;

public static class EmailTemplate
{
    public static (string Text, string Html) Render(EmailMessage message, string baseUrl)
    {
        string? link = message.Path is null ? null : baseUrl + message.Path;
        StringBuilder text = new(message.Text);
        if (link is not null)
            text.Append($"\n\n{link}");
        if (message.Footer is not null)
            text.Append($"\n\n{message.Footer}");
        text.Append("\n\nAKM CRM");

        StringBuilder html = new();
        html.Append("<div style=\"max-width:520px;margin:0 auto;padding:24px;font-family:Segoe UI,Arial,sans-serif;font-size:15px;line-height:1.55;color:#13262c\">");
        html.Append($"<p>{Encode(message.Text)}</p>");
        if (link is not null)
            html.Append($"<p style=\"margin:28px 0\"><a href=\"{WebUtility.HtmlEncode(link)}\" style=\"display:inline-block;padding:11px 22px;border-radius:8px;background:#0b6b76;color:#ffffff;text-decoration:none;font-weight:600\">{WebUtility.HtmlEncode(message.LinkLabel ?? "Aç")}</a></p>")
                .Append($"<p style=\"font-size:13px;color:#5b6f76\">Düğme çalışmazsa bu adresi tarayıcınıza yapıştırın:<br>{WebUtility.HtmlEncode(link)}</p>");
        if (message.Footer is not null)
            html.Append($"<p style=\"font-size:13px;color:#5b6f76\">{Encode(message.Footer)}</p>");
        html.Append("<p style=\"margin-top:28px;font-size:13px;color:#5b6f76\">AKM CRM</p></div>");
        return (text.ToString(), html.ToString());
    }

    private static string Encode(string value) => WebUtility.HtmlEncode(value).Replace("\n", "<br>");
}
