using Infokom.SVG.NET.Atomics;
using Infokom.SVG.NET.Elements;

using System.Xml;

namespace Infokom.SVG.NET
{

	public sealed class SvgDocument
	{
		private readonly XmlDocument _document;
		private readonly SvgRoot _root;

		public SvgLength Width
		{
			get => this._root.Width;
			set => this._root.Width = value;
		}

		public SvgLength Height
		{
			get => this._root.Height;
			set => this._root.Height = value;
		}

		public SvgContainer Root => this._root;

		public XmlDocument Xml => this._document;

		public SvgDocument(
		    SvgLength width,
		    SvgLength height)
		{
			this._document = SvgXml.CreateDocument();

			this._root = new SvgRoot
			{
				Width = width,
				Height = height
			};

			XmlDeclaration declaration =
			    this._document.CreateXmlDeclaration("1.0", "UTF-8", null);

			this._document.AppendChild(declaration);

			XmlElement root = this._root.ToXml(this._document);

			root.SetAttribute("xmlns", SvgXml.Namespace);

			this._document.AppendChild(root);
		}

		public void Add(SvgElement element)
		    => this._root.Add(element);

		public bool Remove(SvgElement element)
		    => this._root.Remove(element);

		public void Save(string path)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(path);

			XmlWriterSettings settings = new()
			{
				Indent = true,
				IndentChars = "    ",
				Encoding = System.Text.Encoding.UTF8
			};

			using XmlWriter writer = XmlWriter.Create(path, settings);

			this._document.Save(writer);
		}

		private sealed class SvgRoot : SvgContainer
		{
			public override string ElementName => "svg";

			public SvgLength Width { get; set; }
			public SvgLength Height { get; set; }

			protected override void WriteAttributes(XmlElement element)
			{
				element.SetAttribute("width", this.Width.ToString());
				element.SetAttribute("height", this.Height.ToString());
			}
		}
	}
}
