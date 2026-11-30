using Infokom.SVG.NET.Attributes;

using System.Xml;

namespace Infokom.SVG.NET.Elements
{
	public abstract class SvgElement
	{
		public string Id { get; set; }
		public string Class { get; set; }
		public string Style { get; set; }
		public string Lang { get; set; }
		public string Role { get; set; }
		public string TabIndex { get; set; }
		public SvgContainer Parent { get; internal set; }

		public SvgPresentation Presentation { get; } = new();

		public abstract string ElementName { get; }

		public XmlElement ToXml(XmlDocument document)
		{
			XmlElement element = SvgXml.CreateElement(document, this.ElementName);

			if (!string.IsNullOrWhiteSpace(this.Id))
				element.SetAttribute("id", this.Id);

			this.WriteAttributes(element);

			this.WriteChildren(element);

			return element;
		}

		protected static void Set(XmlElement element, string name, object? value)
		{
			if (value is not null)
				element.SetAttribute(name, value.ToString()!);
		}

		protected virtual void WriteGlobalAttributes(XmlElement element)
		{
			Set(element, "id", this.Id);
			Set(element, "class", this.Class);
			Set(element, "style", this.Style);
			Set(element, "lang", this.Lang);
			Set(element, "role", this.Role);
			Set(element, "tabindex", this.TabIndex);
		}

		protected virtual void WriteAttributes(XmlElement element)
		{
		}

		protected virtual void WriteChildren(XmlElement element)
		{
		}
	}
}
