using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Configuration;


namespace CEMS.DataAccess
{
    public class ItemPriceCalculation
    {


        public ItemPriceDTO CalculateItemPrice(PurchaseOrderType purchaseOrderType, ItemPriceDTO itempriceDto, int FactoryStateID, TransactionType transactionType)
        {

            BasePurchaseOrderType basepotype = new BasePurchaseOrderType();

            switch (transactionType)
            {
                case TransactionType.PurchaseOrder:

                    switch (purchaseOrderType)
                    {
                        case PurchaseOrderType.MFPLPurchase:

                            if (itempriceDto.dealerStateId == FactoryStateID)
                            {
                                itempriceDto = CalculateItemPriceForWithinMH(BasePurchaseOrderType.WithinMH, itempriceDto);

                            }

                            else
                            {
                                itempriceDto = CalculateItemPriceForWithinMH(BasePurchaseOrderType.OutSideMH, itempriceDto);

                            }

                            break;

                        case PurchaseOrderType.E1Sales:
                            if (itempriceDto.dealerStateId == FactoryStateID)
                            {
                                itempriceDto = CalculateE1ItemPriceForWithinMH(BasePurchaseOrderType.WithinMH, itempriceDto);

                            }

                            else
                            {
                                itempriceDto = CalculateE1ItemPriceForWithinMH(BasePurchaseOrderType.OutSideMH, itempriceDto);

                            }

                            break;
                    }


                    break;

                case TransactionType.SalesOrder:

                    switch (purchaseOrderType)
                    {
                        case PurchaseOrderType.MFPLPurchase:

                            if (itempriceDto.dealerStateId == 13)
                            {
                                itempriceDto = CalculateItemSalesPriceWithinMH(BasePurchaseOrderType.WithinMH, itempriceDto);

                            }

                            else
                            {
                                itempriceDto = CalculateItemSalesPriceWithinMH(BasePurchaseOrderType.OutSideMH, itempriceDto);

                            }

                            break;

                        case PurchaseOrderType.E1Sales:
                            //if (itempriceDto.dealerStateId == 13)
                            //{
                            //    itempriceDto = CalculateItemSalesPriceWithinMH(BasePurchaseOrderType.WithinMH, itempriceDto);

                            //}

                            //else
                            //{
                            //    itempriceDto = CalculateItemSalesPriceWithinMH(BasePurchaseOrderType.OutSideMH, itempriceDto);

                            //}

                            break;
                    }
                    break;


            }

            return itempriceDto;
        }

        private ItemPriceDTO CalculateItemPriceForWithinMH(BasePurchaseOrderType basePurchaseOrderType)
        {
            ItemPriceDTO obj = null;
            ItemPriceDTO itemPriceDTO = new ItemPriceDTO();
            PurchaseOrderDataAccess poDataAcccess = new PurchaseOrderDataAccess();

            switch (basePurchaseOrderType)
            {
                case BasePurchaseOrderType.WithinMH:
                    //calculation


                    obj.AbateValue = Convert.ToDecimal((itemPriceDTO.MRP) * (itemPriceDTO.AbatementPercent / 100));

                    obj.AbatementMRP = (Convert.ToDecimal(itemPriceDTO.MRP - itemPriceDTO.AbateValue));

                    obj.ExciseDuty1 = (Convert.ToDecimal((obj.AbatementMRP) * (itemPriceDTO.ExciseDuty / 100)));

                    obj.BPAD1 = (Convert.ToDecimal(itemPriceDTO.Basicprice) * (itemPriceDTO.DiscountValuePercent / 100));

                    //  obj.BPAD = (Convert.ToDecimal(itemPriceDTO.Basicprice - ((itemPriceDTO.Basicprice) * (itemPriceDTO.DiscountValuePercent / 100)) + (itemPriceDTO.DiscountvalueINR)));

                    obj.BPAD = (Convert.ToDecimal(itemPriceDTO.Basicprice - obj.BPAD1 + (itemPriceDTO.DiscountvalueINR)));

                    obj.BPADEDF = (Convert.ToDecimal(obj.BPAD + obj.ExciseDuty1 + itemPriceDTO.Freight));

                    obj.vat = (Convert.ToDecimal((obj.BPADEDF) * (itemPriceDTO.LocalVat / 100)));

                    obj.Subtotal = (Convert.ToDecimal(obj.BPADEDF + obj.vat));

                    obj.OtherTax1 = (Convert.ToDecimal((obj.Subtotal) * (itemPriceDTO.OtherTax / 100)));

                    obj.DLP = (Convert.ToDecimal(obj.Subtotal + obj.OtherTax1));


                    //-------------------------------------------------------------------------------------------------------------------
                    //obj.MRPQty = (Convert.ToDecimal(itemPriceDTO.MRP) * (Convert.ToDecimal(txtQty.Text)));
                    //obj.AbateValueQty = (Convert.ToDecimal(itemPriceDTO.AbateValue) * (Convert.ToDecimal(txtQty.Text)));
                    //obj.AbatementMRPQty = (Convert.ToDecimal(itemPriceDTO.AbatementMRP) * (Convert.ToDecimal(txtQty.Text)));
                    //obj.BasicpriceQty = (Convert.ToDecimal(itemPriceDTO.Basicprice) * (Convert.ToDecimal(txtQty.Text)));
                    //obj.BPAD1Qty = (Convert.ToDecimal(itemPriceDTO.BPAD1) * (Convert.ToDecimal(txtQty.Text)));
                    //obj.DiscountvalueINRQty = (Convert.ToDecimal(itemPriceDTO.DiscountvalueINR) * (Convert.ToDecimal(txtQty.Text)));
                    //obj.ExciseDuty1Qty = (Convert.ToDecimal(itemPriceDTO.ExciseDuty1) * (Convert.ToDecimal(txtQty.Text)));
                    //obj.BPADQty = (Convert.ToDecimal(itemPriceDTO.BPAD) * (Convert.ToDecimal(txtQty.Text)));
                    //obj.FreightQty = (Convert.ToDecimal(itemPriceDTO.BPADEDF) * (Convert.ToDecimal(txtQty.Text)));
                    //obj.BPADEDFQty = (Convert.ToDecimal(itemPriceDTO.Subtotal) * (Convert.ToDecimal(txtQty.Text)));
                    //obj.SubtotalQty = (Convert.ToDecimal(itemPriceDTO.Subtotal) * (Convert.ToDecimal(txtQty.Text)));
                    //obj.OtherTax1Qty = (Convert.ToDecimal(itemPriceDTO.OtherTax1) * (Convert.ToDecimal(txtQty.Text)));
                    //obj.DLPQty = (Convert.ToDecimal(itemPriceDTO.DLP) * (Convert.ToDecimal(txtQty.Text)));
                    //obj.vatQty = (Convert.ToDecimal(itemPriceDTO.vat) * (Convert.ToDecimal(txtQty.Text)));
                    break;

                case BasePurchaseOrderType.OutSideMH:

                    break;
            }
            return obj;

        }


        private ItemPriceDTO CalculateItemPriceForWithinMH(BasePurchaseOrderType basePurchaseOrderType, ItemPriceDTO obj)
        {

            PurchaseOrderDataAccess poDataAcccess = new PurchaseOrderDataAccess();

            switch (basePurchaseOrderType)
            {
                case BasePurchaseOrderType.WithinMH:
                    //calculation    
                    obj.CSTPerc = 0;
                    obj.CST = 0;
                    //  Commented  For GST Start//
                    //  obj.AbateValue = Convert.ToDecimal((obj.MRP) * (obj.AbatementPercent / 100));

                    //  obj.AbatementMRP = (Convert.ToDecimal(obj.MRP - obj.AbateValue));

                    //  obj.ExciseDuty1 = (Convert.ToDecimal((obj.AbatementMRP) * (obj.ExciseDuty / 100)));//

                    //Commented For GST END //

                    obj.BPAD1 = (Convert.ToDecimal(obj.Basicprice) * (obj.DiscountValuePercent / 100));

                    obj.BPAD = (Convert.ToDecimal(obj.Basicprice - (obj.BPAD1 + obj.DiscountvalueINR)));

                    obj.BPADEDF = (Convert.ToDecimal(obj.BPAD + obj.Freight));

                    //  Commented  For GST Start//
                    //  obj.BPADEDF = (Convert.ToDecimal(obj.BPAD + obj.ExciseDuty1 + obj.Freight));
                    //obj.vat = (Convert.ToDecimal((obj.BPADEDF) * (obj.LocalVat / 100)));
                    //  obj.Subtotal = (Convert.ToDecimal(obj.BPADEDF + obj.vat));//Payble To MFPL
                    //Commented For GST END //

                    obj.SGSTValue = (Convert.ToDecimal((obj.BPADEDF) * (obj.SGST / 100)));
                    obj.CGSTValue = (Convert.ToDecimal((obj.BPADEDF) * (obj.CGST / 100)));
                    obj.IGST = 0;
                    obj.IGSTValue = 0;
                    obj.Subtotal = (Convert.ToDecimal(obj.BPADEDF + obj.SGSTValue + obj.CGSTValue));//Payble To MFPL

                    //obj.OtherTax1 = (Convert.ToDecimal((obj.Subtotal) * (obj.OtherTax / 100)));

                    obj.DLP = (Convert.ToDecimal(obj.Subtotal + obj.OtherTax1));

                    break;

                case BasePurchaseOrderType.OutSideMH:
                    //  Commented  For GST Start//
                    //obj.AbateValue = Convert.ToDecimal((obj.MRP) * (obj.AbatementPercent / 100));
                    //obj.AbatementMRP = (Convert.ToDecimal(obj.MRP - obj.AbateValue));

                    //obj.ExciseDuty1 = (Convert.ToDecimal((obj.AbatementMRP) * (obj.ExciseDuty / 100)));
                    //Commented For GST END //
                    obj.SGST = 0;
                    obj.CGST = 0;
                    obj.SGSTValue = 0;
                    obj.CGSTValue = 0;
                    obj.BPAD1 = (Convert.ToDecimal(obj.Basicprice) * (obj.DiscountValuePercent / 100));//Precetage Discount value
                    obj.BPAD = (Convert.ToDecimal(obj.Basicprice - (obj.BPAD1 + obj.DiscountvalueINR)));//New BAsic Price after Discount
                    obj.BPADEDF = (Convert.ToDecimal(obj.BPAD + obj.Freight));

                    //  Commented  For GST Start//
                    //obj.LocalVat = 0;
                    //obj.vat = 0;
                    // obj.BPADEDF = (Convert.ToDecimal(obj.BPAD + obj.ExciseDuty1 + obj.Freight));
                    //Commented For GST END //


                    //Commented For GST Starts//
                    //  obj.CST = Convert.ToDecimal((obj.BPAD + obj.ExciseDuty1) * (obj.CSTPerc / 100));//Cst Calc 
                    // obj.Subtotal = obj.BPAD + obj.ExciseDuty1 + obj.CST + Decimal.Round(obj.Freight, 0);//Payble To MFPL
                 //   obj.DLP = (Convert.ToDecimal(obj.Subtotal + obj.OtherTax1));
                    //Commented For GST END //

                    obj.IGSTValue = (Convert.ToDecimal((obj.BPADEDF) * (obj.IGST / 100)));
                    obj.Subtotal = obj.BPADEDF  + obj.IGSTValue ;//Payble To MFPL
                    obj.OtherTax1 = (Convert.ToDecimal((obj.Subtotal) * (obj.OtherTax / 100)));
                    obj.DLP = (Convert.ToDecimal(obj.Subtotal + obj.OtherTax1));
                    break;
            }
            return obj;

        }


        private ItemPriceDTO CalculateE1ItemPriceForWithinMH(BasePurchaseOrderType basePurchaseOrderType, ItemPriceDTO obj)
        {

            PurchaseOrderDataAccess poDataAcccess = new PurchaseOrderDataAccess();

            switch (basePurchaseOrderType)
            {
                case BasePurchaseOrderType.WithinMH:
                    obj.CSTPerc = 0;
                    obj.CST = 0;
                    //  Commented  For GST Start//
                    //  obj.AbateValue = Convert.ToDecimal((obj.MRP) * (obj.AbatementPercent / 100));

                    //  obj.AbatementMRP = (Convert.ToDecimal(obj.MRP - obj.AbateValue));

                    //  obj.ExciseDuty1 = (Convert.ToDecimal((obj.AbatementMRP) * (obj.ExciseDuty / 100)));//

                    //Commented For GST END //

                    obj.BPAD1 = (Convert.ToDecimal(obj.Basicprice) * (obj.DiscountValuePercent / 100));

                    obj.BPAD = (Convert.ToDecimal(obj.Basicprice - (obj.BPAD1 + obj.DiscountvalueINR)));

                    obj.BPADEDF = (Convert.ToDecimal(obj.BPAD + obj.Freight));

                    //  Commented  For GST Start//
                    //  obj.BPADEDF = (Convert.ToDecimal(obj.BPAD + obj.ExciseDuty1 + obj.Freight));
                    //obj.vat = (Convert.ToDecimal((obj.BPADEDF) * (obj.LocalVat / 100)));
                    //  obj.Subtotal = (Convert.ToDecimal(obj.BPADEDF + obj.vat));//Payble To MFPL
                    //Commented For GST END //

                    obj.SGSTValue = (Convert.ToDecimal((obj.BPADEDF) * (obj.SGST / 100)));
                    obj.CGSTValue = (Convert.ToDecimal((obj.BPADEDF) * (obj.CGST / 100)));
                    obj.IGST = 0;
                    obj.IGSTValue = 0;
                    obj.Subtotal = (Convert.ToDecimal(obj.BPADEDF + obj.SGSTValue + obj.CGSTValue));//Payble To MFPL

                    //obj.OtherTax1 = (Convert.ToDecimal((obj.Subtotal) * (obj.OtherTax / 100)));

                    obj.DLP = (Convert.ToDecimal(obj.Subtotal + obj.OtherTax1));

                    break;

                case BasePurchaseOrderType.OutSideMH:
                    //  Commented  For GST Start//
                    //obj.AbateValue = Convert.ToDecimal((obj.MRP) * (obj.AbatementPercent / 100));
                    //obj.AbatementMRP = (Convert.ToDecimal(obj.MRP - obj.AbateValue));

                    //obj.ExciseDuty1 = (Convert.ToDecimal((obj.AbatementMRP) * (obj.ExciseDuty / 100)));
                    //Commented For GST END //
                    obj.SGST = 0;
                    obj.CGST = 0;
                    obj.SGSTValue = 0;
                    obj.CGSTValue = 0;
                    obj.BPAD1 = (Convert.ToDecimal(obj.Basicprice) * (obj.DiscountValuePercent / 100));//Precetage Discount value
                    obj.BPAD = (Convert.ToDecimal(obj.Basicprice - (obj.BPAD1 + obj.DiscountvalueINR)));//New BAsic Price after Discount
                    obj.BPADEDF = (Convert.ToDecimal(obj.BPAD + obj.Freight));

                    //  Commented  For GST Start//
                    //obj.LocalVat = 0;
                    //obj.vat = 0;
                    // obj.BPADEDF = (Convert.ToDecimal(obj.BPAD + obj.ExciseDuty1 + obj.Freight));
                    //Commented For GST END //


                    //Commented For GST Starts//
                    //  obj.CST = Convert.ToDecimal((obj.BPAD + obj.ExciseDuty1) * (obj.CSTPerc / 100));//Cst Calc 
                    // obj.Subtotal = obj.BPAD + obj.ExciseDuty1 + obj.CST + Decimal.Round(obj.Freight, 0);//Payble To MFPL
                    //   obj.DLP = (Convert.ToDecimal(obj.Subtotal + obj.OtherTax1));
                    //Commented For GST END //

                    obj.IGSTValue = (Convert.ToDecimal((obj.BPADEDF) * (obj.IGST / 100)));
                    obj.Subtotal = obj.BPADEDF + obj.IGSTValue;//Payble To MFPL
                    obj.OtherTax1 = (Convert.ToDecimal((obj.Subtotal) * (obj.OtherTax / 100)));
                    obj.DLP = (Convert.ToDecimal(obj.Subtotal + obj.OtherTax1));
                    break;
            }
            return obj;

        }




        private ItemPriceDTO CalculateItemSalesPriceWithinMH(BasePurchaseOrderType basePurchaseOrderType, ItemPriceDTO obj)
        {

            PurchaseOrderDataAccess poDataAcccess = new PurchaseOrderDataAccess();

            switch (basePurchaseOrderType)
            {
                case BasePurchaseOrderType.WithinMH:
                    //calculation    






                  //  obj.DLP = (Convert.ToDecimal(obj.Basicprice));

                    break;

                case BasePurchaseOrderType.OutSideMH:


                  //  obj.CST = Convert.ToDecimal((obj.Basicprice) * (obj.CSTPerc / 100));//Cst Calc 

                    /*obj.Subtotal = Decimal.Round(Convert.ToDecimal(obj.Basicprice + obj.CST), 0);*/ //Payble To MFPL
                   // obj.DLP = (Convert.ToDecimal(obj.Basicprice));
                    break;
            }
            return obj;

        }

    }
}
