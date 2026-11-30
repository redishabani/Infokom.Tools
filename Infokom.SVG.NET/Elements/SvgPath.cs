using System.Xml;

namespace Infokom.SVG.NET.Elements
{
	public sealed class SvgPath : SvgElement
	{
		public override string ElementName => "path";
		public string Data { get; set; } = string.Empty;

		protected override void WriteAttributes(XmlElement element) =>
		    Set(element, "d", this.Data);
}
}
