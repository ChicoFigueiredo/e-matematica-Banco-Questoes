using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TokenizingControlTester
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow3 : Window
    {
        public MainWindow3()
        {
            InitializeComponent();

            Loaded += delegate { Tokenizer.Focus(); };

            //Tokenizer.TokenMatcher = text =>
            //                        {
            //                            if (text.Contains(",") || text.Contains(";"))
            //                            {
            //                                // Remove the ';'
            //                                // return text.Substring(0, text.Length - 1).Trim().ToUpper();
            //                                return text.Substring(0, text.Length - 1).Trim();
            //                            }

            //                            return null;
            //                        };


            InitRichTextBoxSource();
            InitRichTextBoxIntellisenseTrigger();
            MessageBox.Show("a");
        }

        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show(string.Join(", ", Tokenizer.Tokens.ToArray<string>()));
        }

        private void Image_MouseDown(object sender, MouseButtonEventArgs e)
        {
            //List<string> lista = new List<string>() { "maria", "jose", "pedro", "caralho", "buceta", "0GP2UNQBWVGHV5LHYP43", "WFO74AXONMLN6DHR11T5", "L4YE2DDGOBV0Y516V2OH", "JS9DQ2BU7IBKCBPN2MWD", "SADHF0L0MGR2OZ2TPCLU", "CL2LJRF2IFSW62OJEU74", "TG1IX0MZGW3H9NE9NYWX", "J85WOK6HIC0R1802IDC4", "A37XUNHU2Z87ODVPBZ47", "8LC8V75PQ23L50NJSJX8", "3MWE1WVWTOLOKXNRY301", "FL4TWG51UI8H10XQUWPP", "2LWP8O5FQPS3K88R56AY", "794LPXVKMDU29H2Q8TLY", "R30YNRV7EM57ZXAUG9W2", "IXHVH2D1OJG21ENVEG1E", "TLCBIBQH6N31EYQT5XRS", "FKQ3QPZ21HEO8G4KMZE0", "J0PYZ5NN67A087W10I9W", "B1QY8KLI0P44GY2QPFT1", "9RH1X7XDYY7E6TK8PMYV", "FNFD9LW7OYFUQ6E6KCNA", "LTKM91QAV2OEO4PIGLS9", "858VEQKKEC5VJYAFJY1E", "GG4FG7GF63LKOSNXHCVY", "QJYRA8X6W0NZFQISKHZZ", "RCDJF8PJ8Y6GQI1R9E28", "KKVIU8TFUYA85J6IYOH6", "Z4U7KKVO5XFZ2EMCH5Y7", "Q75XKETPV37C1W7U1YH7", "IAHBXSLYKYSU8WSU7MTR", "V1UBRXZXA19OOL7PH98O", "AQEAJF2KL3WUL26GZO6C", "UCDA5U2X8J9OGHV2HFPU", "65QN1U4WEVAW9YUKOPJX", "OY61NE0OF3UXXR8UXH91", "DA613715GAGJXFAP3JBH", "C4S0AAZBHFTON6Y63E1S", "IF0SUP4P0XLCFZBKCJY6", "NT7EWIM9I9YJCLK55F13", "8D6NATXEIYU1WYV6E5P4", "DIB4P7DLBL0JMO6Y4RIG", "9OV3G1PV968LOJ5PT1F6", "SEI5FWKHEYXO6W23CHVA", "3PSGX0IX27OJJPUXNFQL", "ML8C8072ACNXS32471TB", "8PEDOJ502BWVDSLUVT99", "XAUQBHQOG5A0UJI4MYR8", "DSDN154PZ6Z9JNVMQNR9", "936TZH2WZRW545QL2NHC", "CWWQX9Y28BK35LFML2P3", "0M52HIH183EEXLVZAUUA", "7LDHNCXKV1ZO5BHM6O67", "R91DSYKTRLFO9FYCCYIK", "GC62KR0A6AAP5IRTL6A5", "1ZGIXMFLIRAIQBB29I9J", "8S7A0VW0RHS2UUAINK7J", "0UKG6DSOHG2MIKNJ1XST", "SE8HP94W4GJBBOBFKSNC", "5V6ZTK2HDOYMADR5KQMQ", "NWIVVKDQC4LQNHKU0Y7T", "N4PWOV3J2BZGXAJVMJWF", "8Q7YEVJRW4JZETK68FD7", "LN9PXRCVGLYRFFRMMNKX", "VW8W50KDXUOVEL5JJONI", "PSH5VWW37MNRWJV5GGS9", "07HE9B73FQ8RSCZ2DFJX", "VGE4RBWDN29V6JQ69HYQ", "NRJNUZ7ZA38HOBMD1A8K", "VRC9HPIHU9XOUKA3ZI9O", "L94KQTCBFJC7YZ9O1AGG", "9G5H2X0OZ2NO0E3S7IUT", "PNDT6KWKRSRP6FVOD0UC", "71BVVCR67U02XXHSBHMY", "KUW0VU6MSGDRWMNJSOBC", "DKPXNK2D5BTXPCSAAAKP", "DXXUC5ZD3TTEZ7UGIT7J", "ANTXWFB5VLT3VHWIS9E7", "PQRE9EJ1UONKE9BR0UDJ", "MK36PRIGLOOQFF1ZUDG9", "4D6VM2DWS29OLW5UUG4Y", "HEGI645LONGEV93KTDT3", "YFV8ZTSDVU6Z8QVGMG6A", "RXI4CGB1F1V9HA3E4ZJS", "E07LHVXIKGWPSUKXF0RE", "D09SIM4YWQCZ9SHYFZBG", "ZJQMOU62J36GPB0NAAXN", "9L7FFVLE9SY1M3V7WXHC", "7AGFX2PP8LR0IZY3DV05", "UKAOKAI936YFI1ABWZUR", "S7EVR1HUCKZLEU72NFLI", "HG0PKN6LFOUNDHFT5SH0", "9JBDIA8GKRWR59Q21JH1", "AX3QIJQ2IDZSI62XWKV7", "UYTXVG2CRB7J5YG3BVL5", "ZI6Y74699ZNTWL15DRLV", "28DCTTMICWHQZLKYYNVX", "EWTYFVSUKAQ0O6TP10PQ", "ZQG2I5OQMG539XN8ZCND", "HMGFMTBAIU6LDTCGHRQP" };
            //Tokenizer.Tokens = lista;
            Tokenizer.TokenStringList = "maria, jose, pedro, caralho, buceta, maria, jose, pedro, caralho, buceta, maria, jose, pedro, caralho, buceta, maria, jose, pedro, caralho, buceta, maria, jose, pedro, caralho, buceta, maria, jose, pedro, caralho, buceta, maria, jose, pedro, caralho, buceta, maria, jose, pedro, caralho, buceta, maria, jose, pedro, caralho, buceta, maria, jose, pedro, caralho, buceta, maria, jose, pedro, caralho, buceta, maria, jose, pedro, caralho, buceta, maria, jose, pedro, caralho, buceta, maria, jose, pedro, caralho, buceta, ";
        }


        public List<String> ContentAssistSource
        {
            get { return (List<String>)GetValue(ContentAssistSourceProperty); }
            set { SetValue(ContentAssistSourceProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ContentAssisteSource.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ContentAssistSourceProperty =
            DependencyProperty.Register("ContentAssistSource", typeof(List<String>), typeof(MainWindow3), new UIPropertyMetadata(new List<string>()));


        public List<char> ContentAssistTriggers
        {
            get { return (List<char>)GetValue(ContentAssistTriggersProperty); }
            set { SetValue(ContentAssistTriggersProperty, value); }
        }


        // Using a DependencyProperty as the backing store for ContentAssistTriggers.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ContentAssistTriggersProperty =
            DependencyProperty.Register("ContentAssistTriggers", typeof(List<char>), typeof(MainWindow3), new UIPropertyMetadata(new List<char>()));

        public bool UseContentAssistTriggers
        {
            get { return (bool)GetValue(UseContentAssistTriggersProperty); }
            set { SetValue(UseContentAssistTriggersProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ContentAssistSource.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty UseContentAssistTriggersProperty =
            DependencyProperty.Register("UseContentAssistTriggers", typeof(bool), typeof(MainWindow3), new UIPropertyMetadata(false));



        private void InitRichTextBoxIntellisenseTrigger()
        {
            ContentAssistTriggers.Add('@');
            ContentAssistTriggers.Add('.');
            UseContentAssistTriggers = false;
        }

        private void InitRichTextBoxSource()
        {
            ContentAssistSource.Add("aaal");
            ContentAssistSource.Add("as");
            ContentAssistSource.Add("aacp");
            ContentAssistSource.Add("aid");
            ContentAssistSource.Add("asap");

            ContentAssistSource.Add("boy");
            ContentAssistSource.Add("big");
            ContentAssistSource.Add("before");
            ContentAssistSource.Add("belong");
            ContentAssistSource.Add("can");
            ContentAssistSource.Add("clever");
            ContentAssistSource.Add("cool");
            ContentAssistSource.Add("data");
            ContentAssistSource.Add("delete");

            Tokenizer.ContentAssistSource = ContentAssistSource;
        }

        private void Image_MouseEnter(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void Image_MouseLeave(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Arrow;
        }
    }
}
