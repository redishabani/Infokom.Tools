using System.Text.RegularExpressions;
using System.Xml;

namespace Infokom.SVG.NET
{
	internal static class SvgXml
	{
		public const string Namespace = "http://www.w3.org/2000/svg";

		public const string NamespacePrefix = "svg";

		public static XmlDocument CreateDocument() => new()
		{
			XmlResolver = null
		};

		public static XmlElement CreateElement(XmlDocument document, string name)
		{
			return document.CreateElement(name, Namespace);
		}
	}
}
