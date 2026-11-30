using System.Xml;

namespace Infokom.SVG.NET.Elements
{
	public abstract class SvgContainer : SvgElement
	{
		private readonly List<SvgElement> _children = [];

		public IReadOnlyList<SvgElement> Children => this._children;

		public void Add(SvgElement element)
		{
			ArgumentNullException.ThrowIfNull(element);

			if (ReferenceEquals(element, this))
				throw new InvalidOperationException("An element cannot contain itself.");

			if (element.Parent is not null)
				throw new InvalidOperationException("The element already belongs to a container.");

			// Prevent cycles in the element tree.
			for (SvgContainer ancestor = this; ancestor is not null; ancestor = ancestor.Parent)
			{
				if (ReferenceEquals(ancestor, element))
					throw new InvalidOperationException("Adding this element would create a cycle.");
			}

			this._children.Add(element);
			element.Parent = this;
		}

		public bool Remove(SvgElement element)
		{
			ArgumentNullException.ThrowIfNull(element);

			if (!this._children.Remove(element))
				return false;

			element.Parent = null;
			return true;
		}

		public void Clear()
		{
			foreach (SvgElement child in this._children)
				child.Parent = null;

			this._children.Clear();
		}

		protected override void WriteChildren(XmlElement element)
		{
			foreach (SvgElement child in this._children)
			{
				_ = element.AppendChild(child.ToXml(element.OwnerDocument!));
			}
		}
	}
}
