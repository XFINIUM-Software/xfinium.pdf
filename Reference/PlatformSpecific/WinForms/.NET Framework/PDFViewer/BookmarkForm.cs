using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Xfinium.Pdf;
using Xfinium.Pdf.Actions;
using Xfinium.Pdf.Destinations;
using Xfinium.Pdf.Graphics;
using Xfinium.Pdf.View;

namespace PDFViewer
{
    public partial class BookmarkForm : Form
    {
        public BookmarkForm()
        {
            InitializeComponent();
        }

        private PdfVisualOutlineItem outlineItem;
        /// <summary>
        /// Gets the outline item created by the user.
        /// </summary>
        public PdfVisualOutlineItem OutlineItem
        {
            get { return outlineItem; }
        }

        public void LoadPages(PdfVisualPageCollection pages)
        {
            var dict = new Dictionary<PdfPage, string>();
            for (int i = 0; i < pages.Count; i++)
            {
                dict.Add(pages[i].Page, $"{i + 1}");
            }

            cbxPageNumber.DataSource = new BindingSource(dict, null);
            cbxPageNumber.DisplayMember = "Value";
            cbxPageNumber.ValueMember = "Key";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            outlineItem = new PdfVisualOutlineItem();
            outlineItem.Title = txtTitle.Text;
            outlineItem.VisualStyle = PdfOutlineItemVisualStyle.Regular;
            if (chkBold.Checked)
            {
                outlineItem.VisualStyle |= PdfOutlineItemVisualStyle.Bold;
            }
            if (chkItalic.Checked)
            {
                outlineItem.VisualStyle |= PdfOutlineItemVisualStyle.Italic;
            }
            outlineItem.Color = new PdfRgbColor(btnColor.BackColor.R, btnColor.BackColor.G, btnColor.BackColor.B);

            PdfPageDirectDestination pdd = new PdfPageDirectDestination();
            pdd.Page = cbxPageNumber.SelectedValue as PdfPage;
            
            PdfGoToAction goToAction = new PdfGoToAction();
            goToAction.Destination = pdd;

            outlineItem.Action = goToAction;
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            if (cd.ShowDialog() == DialogResult.OK)
            {
                btnColor.BackColor = cd.Color;
            }
        }
    }
}
