using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Xfinium.Pdf;
using Xfinium.Pdf.Actions;
using Xfinium.Pdf.Destinations;
using Xfinium.Pdf.Graphics;
using Xfinium.Pdf.View;

namespace PDFViewer
{
    /// <summary>
    /// Interaction logic for BookmarkWindow.xaml
    /// </summary>
    public partial class BookmarkWindow : Window
    {
        private class PageNumbers
        {
            public int Number {  get; set; }

            public PdfVisualPage VisualPage { get; set; }
        }

        public BookmarkWindow()
        {
            InitializeComponent();
        }

        private PdfVisualOutlineItem outlineItem;
        public PdfVisualOutlineItem OutlineItem
        {
            get { return outlineItem; } 
        }
        public void LoadPages(PdfVisualPageCollection pages)
        {
            List<PageNumbers> numbers = new List<PageNumbers>();
            for (int i = 0; i < pages.Count; i++)
            {
                numbers.Add(new PageNumbers() { Number = i + 1, VisualPage = pages[i] });
            }

            cbxPage.ItemsSource = numbers;
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            outlineItem = new PdfVisualOutlineItem();
            outlineItem.Title = txtTitle.Text;
            outlineItem.VisualStyle = PdfOutlineItemVisualStyle.Regular;
            if (chkBold.IsChecked.Value)
            {
                outlineItem.VisualStyle |= PdfOutlineItemVisualStyle.Bold;
            }
            if (chkItalic.IsChecked.Value)
            {
                outlineItem.VisualStyle |= PdfOutlineItemVisualStyle.Italic;
            }

            Color clr = ((cbxColor.SelectedItem as Rectangle).Fill as SolidColorBrush).Color;
            outlineItem.Color = new PdfRgbColor(clr.R, clr.G, clr.B);

            PdfPageDirectDestination pdd = new PdfPageDirectDestination();
            pdd.Page = (cbxPage.SelectedValue as PageNumbers).VisualPage.Page;

            PdfGoToAction goToAction = new PdfGoToAction();
            goToAction.Destination = pdd;

            outlineItem.Action = goToAction;

            DialogResult = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
