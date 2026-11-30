using Infokom.SVG.NET.Atomics;

using System.Xml;

namespace Infokom.SVG.NET.Elements
{
	public sealed class SvgCircle : SvgElement
	{
		public override string ElementName => "circle";

		public SvgLength Cx { get; set; }
		public SvgLength Cy { get; set; }
		public SvgLength R { get; set; }

		protected override void WriteAttributes(XmlElement element)
		{
			Set(element, "cx", this.Cx);
			Set(element, "cy", this.Cy);
			Set(element, "r", this.R);
		}
	}
}
