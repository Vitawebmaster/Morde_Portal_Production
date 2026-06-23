using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CEMS.DTO;
using System.Text;
using CEMS.DataAccess;

namespace CEMS.WebView.ExtensionMethod
{
    public static class ItemPriceExtensionMethod
    {

        public static string ItemPriceHTML(this PurchaseOrderDTONew purchaseorderDTO)
        {
            ItemPriceCalculation itempriceCalculation = new ItemPriceCalculation();
            //PurchaseOrderDataAccess poDataAcccess = new PurchaseOrderDataAccess();
            //BasePurchaseOrderType basePurchaseOrderType = new BasePurchaseOrderType();
            //PurchaseOrderType purchaseOrderType = new PurchaseOrderType();
            StringBuilder sb = new StringBuilder();
            //sb.Append("<div class='modal fade' id='compose-modal' style='z-index:1400' tabindex='-1' role='dialog' aria-hidden='true'>");
            sb.Append(" <div class='modal-dialog'>");
            sb.Append("<div class='modal-content'>");
            sb.Append("  <div class='modal-header'>");
            sb.Append("<button type='button' class='close' data-dismiss='modal' aria-hidden='true'>&times;</button>");
            sb.Append("<h4 class='modal-title'><i class='fa fa-envelope-o'></i> Item Price Details : "+purchaseorderDTO.Description + "</h4>" );
            sb.Append(" </div>");
            sb.Append("<form action='#' method='post'>");
            sb.Append("<div class='modal-body'>");

            sb.Append("<table  class='table table-bordered table-striped' width='100%'><tr>");
            sb.Append("<tr><td >Conditions</td><td align=" + "center" + ">Rate</td><td align=" + "center" + ">Value/Unit</td><td align=" + "center" + ">Total</td></tr>");
            sb.Append("<tr><td >MRP:</td><td></td><td align=" + "right" + ">" + purchaseorderDTO.MRP.ToString("#,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.MRPQty.ToString("##,##0.##") + "</td></tr>");
            //sb.Append("<tr><td >Abatement%:</td><td align=" + "right" + ">" + purchaseorderDTO.AbatementPercent + "%" + "</td><td align=" + "right" + ">" + purchaseorderDTO.AbateValue.ToString("#,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.AbateValueQty.ToString("#,##0.##") + "</td></tr>");
            //sb.Append("<tr><td >Abatement MRP:</td><td></td><td align=" + "right" + ">" + purchaseorderDTO.AbatementMRP + "</td><td align=" + "right" + ">" + purchaseorderDTO.AbatementMRPQty.ToString("#,##0.##") + "</td></tr>");
            sb.Append("<tr><td >Basic price:</td><td></td><td align=" + "right" + ">" + purchaseorderDTO.Basicprice + "</td><td align=" + "right" + ">" + purchaseorderDTO.BasicpriceQty.ToString("#,##0.##") + "</td></tr>");
            sb.Append("<tr><td> Primary Discount (%):</td><td align=" + "right" + ">" + purchaseorderDTO.DiscountValuePercent + "%" + "</td><td align=" + "right" + ">" + purchaseorderDTO.BPAD1.ToString("#,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.BPAD1Qty.ToString("#,##0.##") + "</td></tr>");
            sb.Append(" <tr><td>Primary Discount (Rs): </td><td align=" + "right" + ">" + purchaseorderDTO.DiscountvalueINR + "</td><td align=" + "right" + ">" + purchaseorderDTO.DiscountvalueINR.ToString("#,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.DiscountvalueINRQty.ToString("#,##0.##") + "</td></tr>");
            //sb.Append(" <tr><td>Excise Duty:</td><td align=" + "right" + ">" + purchaseorderDTO.ExciseDuty + "</td><td align=" + "right" + ">" + purchaseorderDTO.ExciseDuty1.ToString("#,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.ExciseDuty1Qty.ToString("#,##0.##") + "</td></tr>");
            sb.Append(" <tr><td> Basic Price After Discount:</td><td></td><td align=" + "right" + ">" + purchaseorderDTO.BPAD.ToString("##,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.BPADQty.ToString("##,##0.##") + "</td></tr>");
            sb.Append(" <tr><td> Freight:</td><td align=" + "right" + ">" + purchaseorderDTO.Freight + "</td><td align=" + "right" + ">" + purchaseorderDTO.Freight.ToString("#,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.FreightQty.ToString("#,##0.##") + "</td></tr>");
            //sb.Append(" <tr><td> BPAD + ED + Freight:</td><td></td><td align=" + "right" + ">" + purchaseorderDTO.BPADEDF + "</td><td align=" + "right" + ">" + purchaseorderDTO.BPADEDFQty.ToString("#,##0.##") + "</td></tr>");
            sb.Append(" <tr><td> BPAD + Freight:</td><td></td><td align=" + "right" + ">" + purchaseorderDTO.BPADEDF + "</td><td align=" + "right" + ">" + purchaseorderDTO.BPADEDFQty.ToString("#,##0.##") + "</td></tr>");
            if (purchaseorderDTO.factoryStateId == purchaseorderDTO.DealerStateId)

            // if (purchaseorderDTO.LocalVat!=0 || purchaseorderDTO.CST<=0)
            {
                sb.Append(" <tr><td>CGST:</td><td align=" + "right" + ">" +decimal.Round(purchaseorderDTO.CGST,2) + "%" + "</td><td align=" + "right" + ">" + purchaseorderDTO.CGSTValue.ToString("#,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.CGSTValueQty.ToString("#,##0.##") + "</td></tr>");
                sb.Append(" <tr><td>SGST:</td><td align=" + "right" + ">" + decimal.Round(purchaseorderDTO.SGST, 2) + "%" + "</td><td align=" + "right" + ">" + purchaseorderDTO.SGSTValue.ToString("#,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.SGSTValueQty.ToString("#,##0.##") + "</td></tr>");
                // sb.Append(" <tr><td>VAT:</td><td align=" + "right" + ">" + purchaseorderDTO.LocalVat + "%" + "</td><td align=" + "right" + ">" + purchaseorderDTO.vat.ToString("#,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.vatQty.ToString("#,##0.##") + "</td></tr>");

            }
            else
            {
                sb.Append(" <tr><td>IGST:</td><td align=" + "right" + ">" + decimal.Round(purchaseorderDTO.IGST, 2) + "%" + "</td><td align=" + "right" + ">" + purchaseorderDTO.IGSTValue.ToString("#,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.IGSTValueQty.ToString("#,##0.##") + "</td></tr>");
                //sb.Append(" <tr><td>CST:</td><td align=" + "right" + ">" + purchaseorderDTO.CSTPerc + "%" + "</td><td align=" + "right" + ">" + purchaseorderDTO.CST.ToString("#,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.CSTPercQty.ToString("#,##0.##") + "</td></tr>");
            }


            sb.Append(" <tr><td>Payable To MFPL:</td><td><b>Sub Total</b></td><td align=" + "right" + ">" + purchaseorderDTO.Subtotal.ToString("#,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.SubtotalQty.ToString("#,##0.##") + "</td></tr>");
            //sb.Append(" <tr><td>Other Tax(%) :</td><td align=" + "right" + ">" + purchaseorderDTO.OtherTax + "%" + "</td><td align=" + "right" + ">" + purchaseorderDTO.OtherTax1.ToString("#,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.OtherTax1Qty.ToString("#,##0.##") + "</td></tr>");
            sb.Append(" <tr><td></td><td><b>Dealers Landed Price:  </b></td><td align=" + "right" + ">" + purchaseorderDTO.DLP.ToString("#,##0.##") + "</td><td align=" + "right" + ">" + purchaseorderDTO.DLPQty.ToString("#,##0.##") + "</td></tr>");
            sb.Append("</tr></table>");


            sb.Append(" </div>");
            sb.Append(" <div class='modal-footer clearfix'>");

            sb.Append("  <button type='button' class='btn btn-danger' data-dismiss='modal'><i class='fa fa-times'></i> Discard</button>");
            sb.Append("</div>");
            sb.Append(" </form>");

            sb.Append(" </div>");
            sb.Append("</div>");
            //sb.Append("</div>");


            return sb.ToString();


        }

        public static string SOItemPriceHTML(this SalesOrderDTONew SalesorderDTO)
        {
            ItemPriceCalculation itempriceCalculation = new ItemPriceCalculation();
            //PurchaseOrderDataAccess poDataAcccess = new PurchaseOrderDataAccess();
            //BasePurchaseOrderType basePurchaseOrderType = new BasePurchaseOrderType();
            //PurchaseOrderType purchaseOrderType = new PurchaseOrderType();
            StringBuilder sb = new StringBuilder();
            //sb.Append("<div class='modal fade' id='compose-modal' style='z-index:1400' tabindex='-1' role='dialog' aria-hidden='true'>");
            sb.Append(" <div class='modal-dialog'>");
            sb.Append("<div class='modal-content'>");
            sb.Append("  <div class='modal-header'>");
            sb.Append("<button type='button' class='close' data-dismiss='modal' aria-hidden='true'>&times;</button>");
            sb.Append("<h4 class='modal-title'><i class='fa fa-envelope-o'></i> Item Price Details</h4>");
            sb.Append(" </div>");
            sb.Append("<form action='#' method='post'>");
            sb.Append("<div class='modal-body'>");

            sb.Append("<table  class='table table-bordered table-striped' width='100%'><tr>");
            sb.Append("<tr><td >Conditions</td><td>Rate</td><td>Value/Unit</td><td>Total</td></tr>");
            //sb.Append("<tr><td >MRP:</td><td></td><td>" + SalesorderDTO.MRP + "</td>" + SalesorderDTO.MRP + "<td>"); //+"</td><td>" + SalesorderDTO.MRP + "</td></tr>"
            sb.Append("<tr><td >MRP:</td><td></td><td>" + SalesorderDTO.MRP + "</td><td>" + SalesorderDTO.MRP + "</td></tr>");

            sb.Append("<tr><td >Dealer Sales Price(WithOut VAT):</td><td></td><td>" + SalesorderDTO.DealerSellingPrice + "</td><td>" + SalesorderDTO.DealerSellingPrice + "</td></tr>");

            //sb.Append(" <tr><td>VAT</td><td>" + SalesorderDTO.VAT + "%" + "</td><td>" + SalesorderDTO.VAT + "</td><td>" + SalesorderDTO.VatValue + "</td></tr>");
            sb.Append(" <tr><td>Sales Price (With VAT)</td><td><b>Sub Total</b></td><td>" + SalesorderDTO.MRPVAlue + "</td><td>" + SalesorderDTO.MRPVAlue + "</td></tr>");

            sb.Append("</tr></table>");


            sb.Append(" </div>");
            sb.Append(" <div class='modal-footer clearfix'>");

            sb.Append("  <button type='button' class='btn btn-danger' data-dismiss='modal'><i class='fa fa-times'></i> Discard</button>");
            sb.Append("</div>");
            sb.Append(" </form>");

            sb.Append(" </div>");
            sb.Append("</div>");
            //sb.Append("</div>");


            return sb.ToString();


        }


        public static string POReplinishmentPriceHTML(this POReplinishmentDTO purchaseorderDTO)
        {
            ItemPriceCalculation itempriceCalculation = new ItemPriceCalculation();
            //PurchaseOrderDataAccess poDataAcccess = new PurchaseOrderDataAccess();
            //BasePurchaseOrderType basePurchaseOrderType = new BasePurchaseOrderType();
            //PurchaseOrderType purchaseOrderType = new PurchaseOrderType();
            StringBuilder sb = new StringBuilder();
            // sb.Append("<div class='modal fade' id='compose-modal' style='z-index:1400' tabindex='-1' role='dialog' aria-hidden='true'>");
            sb.Append(" <div class='modal-dialog'>");
            sb.Append("<div class='modal-content'>");
            sb.Append("  <div class='modal-header'>");
            sb.Append("<button type='button' class='close' data-dismiss='modal' aria-hidden='true'>&times;</button>");
            sb.Append("<h4 class='modal-title'><i class='fa fa-envelope-o'></i> Item Price Details</h4>");
            sb.Append(" </div>");
            sb.Append("<form action='#' method='post'>");
            sb.Append("<div class='modal-body'>");

            sb.Append("<table  class='table table-bordered table-striped' width='100%'><tr>");
            sb.Append("<tr><td >Conditions</td><td>Rate</td><td>Value/Unit</td><td>Total</td></tr>");
            sb.Append("<tr><td >MRP:</td><td></td><td>" + purchaseorderDTO.MRP + "</td><td>" + purchaseorderDTO.MRPQty + "</td></tr>");
            sb.Append("<tr><td >Abatement%:</td><td>" + purchaseorderDTO.AbatementPercent + "%" + "</td><td>" + purchaseorderDTO.AbateValue + "</td><td>" + purchaseorderDTO.AbateValueQty + "</td></tr>");
            sb.Append("<tr><td >Abatement MRP:</td><td></td><td>" + purchaseorderDTO.AbatementMRP + "</td><td>" + purchaseorderDTO.AbatementMRPQty + "</td></tr>");
            sb.Append("<tr><td >Basic price:</td><td></td><td>" + purchaseorderDTO.Basicprice + "</td><td>" + purchaseorderDTO.BasicpriceQty + "</td></tr>");
            sb.Append("<tr><td> Primary Discount (%):</td><td>" + purchaseorderDTO.DiscountValuePercent + "%" + "</td><td>" + purchaseorderDTO.BPAD1 + "</td><td>" + purchaseorderDTO.BPAD1Qty + "</td></tr>");
            sb.Append(" <tr><td>Primary Discount (Rs): </td><td>" + purchaseorderDTO.DiscountvalueINR + "</td><td>" + purchaseorderDTO.DiscountvalueINR + "</td><td>" + purchaseorderDTO.DiscountvalueINRQty + "</td></tr>");
            sb.Append(" <tr><td>Excise Duty:</td><td>" + purchaseorderDTO.ExciseDuty + "</td><td>" + purchaseorderDTO.ExciseDuty1 + "</td><td>" + purchaseorderDTO.ExciseDuty1Qty + "</td></tr>");
            sb.Append(" <tr><td> Basic price after discount:</td><td></td><td>" + purchaseorderDTO.BPAD + "</td><td>" + purchaseorderDTO.BPADQty + "</td></tr>");
            sb.Append(" <tr><td> Freight:</td><td>" + purchaseorderDTO.Freight + "</td><td>" + purchaseorderDTO.Freight + "</td><td>" + purchaseorderDTO.FreightQty + "</td></tr>");
            sb.Append(" <tr><td> BPAD + ED + Freight:</td><td></td><td>" + purchaseorderDTO.BPADEDF + "</td><td>" + purchaseorderDTO.BPADEDFQty + "</td></tr>");
            sb.Append(" <tr><td>VAT:</td><td>" + purchaseorderDTO.LocalVat + "%" + "</td><td>" + purchaseorderDTO.vat + "</td><td>" + purchaseorderDTO.vatQty + "</td></tr>");
            sb.Append(" <tr><td>Payable To MFPL:</td><td><b>Sub Total</b></td><td>" + purchaseorderDTO.Subtotal + "</td><td>" + purchaseorderDTO.SubtotalQty + "</td></tr>");
            sb.Append(" <tr><td>Other Tax(%) :</td><td>" + purchaseorderDTO.OtherTax + "%" + "</td><td>" + purchaseorderDTO.OtherTax1 + "</td><td>" + purchaseorderDTO.OtherTax1Qty + "</td></tr>");
            sb.Append(" <tr><td></td><td><b>Dealers Landed Price:  </b></td><td>" + purchaseorderDTO.DLP + "</td><td>" + purchaseorderDTO.DLPQty + "</td></tr>");
            sb.Append("</tr></table>");


            sb.Append(" </div>");
            sb.Append(" <div class='modal-footer clearfix'>");

            sb.Append("  <button type='button' class='btn btn-danger' data-dismiss='modal'><i class='fa fa-times'></i> Discard</button>");
            sb.Append("</div>");
            sb.Append(" </form>");

            sb.Append(" </div>");
            sb.Append("</div>");
            //sb.Append("</div>");


            return sb.ToString();


        }
    }
}