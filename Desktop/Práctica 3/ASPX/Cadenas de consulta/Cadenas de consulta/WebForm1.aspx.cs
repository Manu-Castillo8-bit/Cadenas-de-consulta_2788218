using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Cadenas_de_consulta
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnConfirm_Click1(object sender, EventArgs e)
        {
            string Encode(object v) => Server.UrlEncode(Convert.ToString(v) ?? string.Empty);

            string url = string.Format(
                "ProductConfirmSessionVariables.aspx?ddlCategory={0}&ddlSupplier={1}&strProduct={2}&strDescription={3}&strImage={4}&decPrice={5}&bytNumberInStock={6}&bytNumberOnOrder={7}&bytReorderLevel={8}",
                Encode(ddlCategory.SelectedValue),
                Encode(ddlSupplier.SelectedValue),
                Encode(txtProduct.Text),
                Encode(txtDescription.Text),
                Encode(txtImage.Text),
                Encode(txtPrice.Text),
                Encode(txtNumberInStock.Text),
                Encode(txtNumberOnOrder.Text),
                Encode(txtReorderLevel.Text)
            );

            // Validación adicional: rechazar o limpiar CR/LF si es necesario
            if (url.IndexOf('\n') >= 0 || url.IndexOf('\r') >= 0)
            {
                // manejar error: mostrar mensaje al usuario o limpiar los campos
                throw new ArgumentException("Entrada no válida en los campos.");
            }

            Response.Redirect(url, false);
        }
    }
}