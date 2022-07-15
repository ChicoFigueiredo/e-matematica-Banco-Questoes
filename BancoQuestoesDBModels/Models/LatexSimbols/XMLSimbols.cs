using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BancoQuestoesDBModels.Model.LatexSimbols
{
	// https://xmltocsharp.azurewebsites.net
	// https://github.com/msyoung/XmlToCSharp.git

	[XmlRoot(ElementName = "formatVersion")]
	public class FormatVersion
	{
		[XmlAttribute(AttributeName = "major")]
		public string Major { get; set; }
		[XmlAttribute(AttributeName = "minor")]
		public string Minor { get; set; }
	}

	[XmlRoot(ElementName = "preamble")]
	public class Preamble
	{
		[XmlElement(ElementName = "class")]
		public string Class { get; set; }
		[XmlElement(ElementName = "arguments")]
		public string Arguments { get; set; }
		[XmlElement(ElementName = "additional")]
		public string Additional { get; set; }
	}

	[XmlRoot(ElementName = "package")]
	public class Package
	{
		[XmlElement(ElementName = "name")]
		public string Name { get; set; }
		[XmlElement(ElementName = "arguments")]
		public string Arguments { get; set; }
	}

	[XmlRoot(ElementName = "unicodeCommandPackages")]
	public class UnicodeCommandPackages
	{
		[XmlElement(ElementName = "package")]
		public Package Package { get; set; }
	}

	[XmlRoot(ElementName = "commandDefinition")]
	public class CommandDefinition
	{
		[XmlElement(ElementName = "latexCommand")]
		public string LatexCommand { get; set; }
		[XmlElement(ElementName = "unicodeCommand")]
		public string UnicodeCommand { get; set; }
		[XmlElement(ElementName = "mathMode")]
		public bool MathMode { get; set; }
		[XmlElement(ElementName = "forcePNG")]
		public bool ForcePNG { get; set; }
		[XmlElement(ElementName = "package")]
		public Package Package { get; set; }
	}

	[XmlRoot(ElementName = "symbols")]
	public class Symbols
	{
		[XmlElement(ElementName = "formatVersion")]
		public FormatVersion FormatVersion { get; set; }
		[XmlElement(ElementName = "symbolGroupName")]
		public List<string> SymbolGroupName { get; set; }
		[XmlElement(ElementName = "preamble")]
		public Preamble Preamble { get; set; }
		[XmlElement(ElementName = "unicodeCommandPackages")]
		public UnicodeCommandPackages UnicodeCommandPackages { get; set; }
		[XmlElement(ElementName = "commandDefinition")]
		public List<CommandDefinition> CommandDefinition { get; set; }
	}

}
