using Infokom.SVG.NET.Atomics;

using System.Xml;

namespace Infokom.SVG.NET.Elements
{
	public sealed class SvgRect : SvgElement
	{
		public override string ElementName => "rect";

		public SvgLength X { get; set; }
		public SvgLength Y { get; set; }
		public SvgLength Width { get; set; }
		public SvgLength Height { get; set; }
		public SvgLength Rx { get; set; }
		public SvgLength Ry { get; set; }

		protected override void WriteAttributes(XmlElement element)
		{
			Set(element, "x", this.X);
			Set(element, "y", this.Y);
			Set(element, "width", this.Width);
			Set(element, "height", this.Height);

			if (this.Rx.Value != 0) Set(element, "rx", this.Rx);
			if (this.Ry.Value != 0) Set(element, "ry", this.Ry);
		}
	}
}
