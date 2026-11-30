using Infokom.SVG.NET.Atomics;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;

namespace Infokom.SVG.NET.Attributes
{



	public sealed class SvgPresentation
	{
		public SvgPaint? Fill { get; set; }
		public SvgPaint? Stroke { get; set; }
		public SvgLength? StrokeWidth { get; set; }

		public SvgOpacity? Opacity { get; set; }
		public SvgOpacity? FillOpacity { get; set; }
		public SvgOpacity? StrokeOpacity { get; set; }

		public SvgColor? Color { get; set; }
		public SvgFillRule? FillRule { get; set; }
		public SvgFillRule? ClipRule { get; set; }

		public SvgStrokeLineCap? StrokeLineCap { get; set; }
		public SvgStrokeLineJoin? StrokeLineJoin { get; set; }
		public double? StrokeMiterLimit { get; set; }
		public string StrokeDashArray { get; set; }
		public SvgLength? StrokeDashOffset { get; set; }

		public SvgVisibility? Visibility { get; set; }
		public SvgDisplay? Display { get; set; }
		public SvgPaintOrder? PaintOrder { get; set; }
		public SvgVectorEffect? VectorEffect { get; set; }

		public SvgShapeRendering? ShapeRendering { get; set; }
		public SvgTextRendering? TextRendering { get; set; }
		public SvgImageRendering? ImageRendering { get; set; }
		public SvgPointerEvents? PointerEvents { get; set; }

		public void WriteXml(XmlElement element)
		{
			Set(element, "fill", this.Fill);
			Set(element, "stroke", this.Stroke);
			Set(element, "stroke-width", this.StrokeWidth);
			Set(element, "opacity", this.Opacity);
			Set(element, "fill-opacity", this.FillOpacity);
			Set(element, "stroke-opacity", this.StrokeOpacity);
			Set(element, "color", this.Color);
			Set(element, "fill-rule", this.FillRule);
			Set(element, "clip-rule", this.ClipRule);
			Set(element, "stroke-linecap", this.StrokeLineCap);
			Set(element, "stroke-linejoin", this.StrokeLineJoin);
			Set(element, "stroke-miterlimit", this.StrokeMiterLimit);
			Set(element, "stroke-dasharray", this.StrokeDashArray);
			Set(element, "stroke-dashoffset", this.StrokeDashOffset);
			Set(element, "visibility", this.Visibility);
			Set(element, "display", this.Display);
			Set(element, "paint-order", this.PaintOrder);
			Set(element, "vector-effect", this.VectorEffect);
			Set(element, "shape-rendering", this.ShapeRendering);
			Set(element, "text-rendering", this.TextRendering);
			Set(element, "image-rendering", this.ImageRendering);
			Set(element, "pointer-events", this.PointerEvents);
		}

		private static void Set(XmlElement element, string name, object? value)
		{
			if (value is null) return;

			string text = value switch
			{
				Enum e => ToSvgEnum(e),
				double d => d.ToString("G", CultureInfo.InvariantCulture),
				_ => value.ToString()!
			};

			element.SetAttribute(name, text);
		}

		private static string ToSvgEnum(Enum value) =>
		    value.ToString().ToLowerInvariant().Replace('_', '-');
	}
}
