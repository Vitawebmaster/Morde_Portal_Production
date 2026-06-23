using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using CEMS.DTO;


namespace CEMS.DataAccess
{
    public class PurchaseOrderDataAccess : IpurchaseOrderDataAccess
    {
        public DataSet GetStateName()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select StateID,State from StateMaster where  IsActive=1 order by WhenEntered desc";

            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return ds1;
        }

        public PurchaseOrderDTONew GetPODetails(int PONumber)
        {
            PurchaseOrderDTONew PODTO = new PurchaseOrderDTONew();

            return PODTO;
        }

        public List<PurchaseOrderDTONew> GetPODetailsForEdit(int PONumber)
        {
            var list = new List<PurchaseOrderDTONew>();
            DataSet ds = new DataSet();
            string sp_name = "Proc_CEMSRevamp_PODetails";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@POID", PONumber);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param);
                //fill item details
                for (int k = 0; k < ds.Tables[1].Rows.Count; k++)
                {
                    PurchaseOrderDTONew obj = new PurchaseOrderDTONew();
                    //fill header
                    obj.AddedFromUI = false;
                    obj.IsAddedToCart = true;
                    obj.index = k + 1;
                    obj.VendorID = ds.Tables[0].Rows[0]["VendorID"].ToString();
                    obj.UserID = ds.Tables[0].Rows[0]["UserID"].ToString();
                    obj.POCuurentDate = ds.Tables[0].Rows[0]["POCuurentDate"].ToString();
                    obj.POOrgID = ds.Tables[0].Rows[0]["POOrgID"].ToString();
                    obj.DealerID = Convert.ToInt32(ds.Tables[0].Rows[0]["DealerID"].ToString());
                    obj.incotermID = ds.Tables[0].Rows[0]["IncoTermID"].ToString();
                    obj.PaymentTermID = ds.Tables[0].Rows[0]["PaymentTermID"].ToString();
                    obj.POStatusID = ds.Tables[0].Rows[0]["POStatusID"].ToString();
                    obj.DeliveryDate = ds.Tables[0].Rows[0]["DeliveryDate"].ToString();
                    obj.PONumber = ds.Tables[0].Rows[0]["PONumber"].ToString();
                    obj.factoryStateId =Convert.ToInt32( ds.Tables[0].Rows[0]["FactoryStateID"].ToString());
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["IsCForm"].ToString()))
                    {
                        obj.IsCForm = Convert.ToBoolean(ds.Tables[0].Rows[0]["IsCForm"].ToString());
                    }
                    else
                    {
                        obj.IsCForm = false;
                    }


                    //Fill Items Details
                    obj.POItemID = ds.Tables[1].Rows[k]["POItemId"].ToString();
                    obj.POID = ds.Tables[1].Rows[k]["POID"].ToString();
                    obj.ModelID = ds.Tables[1].Rows[k]["ModelID"].ToString();
                    obj.BaseUOMKG = ds.Tables[1].Rows[k]["Qty"].ToString();
                    obj.Quantity = Convert.ToDecimal(ds.Tables[1].Rows[k]["Qty"].ToString());
                    obj.UOMID = ds.Tables[1].Rows[k]["UOMID"].ToString();
                    //obj.POStatusID = ds.Tables[1].Rows[k]["StatusID"].ToString();
                    obj.FreeOfCharge = Convert.ToBoolean(ds.Tables[1].Rows[k]["FreeOfCharge"].ToString());
                    obj.ItemCode = ds.Tables[1].Rows[k]["ItemNo"].ToString();
                    obj.Description = ds.Tables[1].Rows[k]["Description"].ToString();
                    obj.UOM = ds.Tables[1].Rows[k]["UOMName"].ToString();
                    obj.POItemDownloadStatusId = Convert.ToInt32(ds.Tables[1].Rows[k]["ExcelDownLoadStatus"].ToString());
                    obj.POItemStatusId = Convert.ToInt32(ds.Tables[1].Rows[k]["ItemStatusID"].ToString());
                    if (!string.IsNullOrEmpty(ds.Tables[1].Rows[k]["IsActive"].ToString()))
                    {
                        obj.IsActive = Convert.ToBoolean(ds.Tables[1].Rows[k]["IsActive"].ToString());
                    }
                    else
                    {
                        obj.IsActive = true;
                    }
                    obj.SAPItemNo = Convert.ToInt32(ds.Tables[1].Rows[k]["SapItemNo"].ToString());

                    //obj.ItemDeliveryDate=ds.ta
                    //Fill Price Details
                    obj.POItemPriceID = ds.Tables[1].Rows[k]["POItemPriceID"].ToString();
                    obj.POItemID = ds.Tables[1].Rows[k]["pricePOItemID"].ToString();
                    obj.MRP = Convert.ToDecimal(ds.Tables[1].Rows[k]["MRP"].ToString());
                    obj.MRPQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["MRPQty"].ToString());
                    obj.AbatementPercent = Convert.ToDecimal(ds.Tables[1].Rows[k]["AbatementPercent"].ToString());
                    if (!string.IsNullOrEmpty(ds.Tables[1].Rows[k]["AbateValue"].ToString()))
                    {
                        obj.AbateValue = Convert.ToDecimal(ds.Tables[1].Rows[k]["AbateValue"].ToString());
                    }
                    else
                    {
                        obj.AbateValue = 0;
                    }
                    //obj.AbateValue = Convert.ToDecimal(ds.Tables[2].Rows[k]["AbateValue"].ToString());
                    obj.AbateValueQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["AbateValueQty"].ToString());
                    obj.AbatementMRP = Convert.ToDecimal(ds.Tables[1].Rows[k]["AbatementMRP"].ToString());
                    obj.AbatementMRPQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["AbatementMRPQty"].ToString());
                    obj.Basicprice = Convert.ToDecimal(ds.Tables[1].Rows[k]["Basicprice"].ToString());
                    obj.BasicpriceQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["BasicpriceQty"].ToString());

                    if (!string.IsNullOrEmpty(ds.Tables[1].Rows[k]["DiscountValuePercent"].ToString()))
                    {
                        obj.DiscountValuePercent = Convert.ToDecimal(ds.Tables[1].Rows[k]["DiscountValuePercent"].ToString());
                    }
                    else
                    {
                        obj.DiscountValuePercent = 0;
                    }
                    // obj.DiscountValuePercent = Convert.ToDecimal(ds.Tables[2].Rows[k]["DiscountValuePercent"].ToString());
                    obj.BPAD1 = Convert.ToDecimal(ds.Tables[1].Rows[k]["BPAD1"].ToString());
                    obj.BPAD = Convert.ToDecimal(ds.Tables[1].Rows[k]["BPAD"].ToString());
                    obj.BPAD1Qty = Convert.ToDecimal(ds.Tables[1].Rows[k]["BPAD1Qty"].ToString());
                    obj.DiscountvalueINR = Convert.ToDecimal(ds.Tables[1].Rows[k]["DiscountValueINR"].ToString());
                    obj.DiscountvalueINRQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["DiscountvalueINRQty"].ToString());
                    obj.ExciseDuty = Convert.ToDecimal(ds.Tables[1].Rows[k]["PriceExciseDuity"].ToString());
                    obj.ExciseDuty1 = Convert.ToDecimal(ds.Tables[1].Rows[k]["ExciseDuty1"].ToString());
                    obj.ExciseDuty1Qty = Convert.ToDecimal(ds.Tables[1].Rows[k]["ExciseDuty1Qty"].ToString());
                    obj.BPADQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["BPADQty"].ToString());
                    obj.Freight = Convert.ToDecimal(ds.Tables[1].Rows[k]["Freight"].ToString());
                    obj.FreightQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["FreightQty"].ToString());
                    obj.BPADEDF = Convert.ToDecimal(ds.Tables[1].Rows[k]["BPADEDF"].ToString());
                    obj.BPADEDFQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["BPADEDFQty"].ToString());
                    obj.LocalVat = Convert.ToDecimal(ds.Tables[1].Rows[k]["localVat"].ToString());
                    obj.vat = Convert.ToDecimal(ds.Tables[1].Rows[k]["vat"].ToString());
                    obj.vatQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["vatqty"].ToString());
                    obj.subtotal = Convert.ToDecimal(ds.Tables[1].Rows[k]["Subtotal"].ToString());
                    obj.Subtotal = Convert.ToDecimal(ds.Tables[1].Rows[k]["Subtotal"].ToString());
                    obj.SubtotalQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["SubtotalQty"].ToString());
                    obj.OtherTax = Convert.ToDecimal(ds.Tables[1].Rows[k]["OtherTax"].ToString());
                    obj.OtherTax1 = Convert.ToDecimal(ds.Tables[1].Rows[k]["OtherTax1"].ToString());
                    if (!string.IsNullOrEmpty(ds.Tables[1].Rows[k]["E1Commission"].ToString()))
                    {
                        obj.E1Commission = Convert.ToDecimal(ds.Tables[1].Rows[k]["E1Commission"].ToString());
                    }
                    else
                    {
                        obj.E1Commission = 0;
                    }

                    //  obj.E1Commission = Convert.ToDecimal(ds.Tables[2].Rows[k]["E1Commission"].ToString());
                    if (!string.IsNullOrEmpty(ds.Tables[1].Rows[k]["E1CommissionPer"].ToString()))
                    {
                        obj.E1CommissionPer = Convert.ToDecimal(ds.Tables[1].Rows[k]["E1CommissionPer"].ToString());
                    }
                    else
                    {
                        obj.E1CommissionPer = 0;
                    }

                    // obj.E1CommissionPer = Convert.ToDecimal(ds.Tables[2].Rows[k]["E1CommissionPer"].ToString());


                    obj.E1CommissionPerQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["E1CommissionPerQty"].ToString());

                    if (!string.IsNullOrEmpty(ds.Tables[1].Rows[k]["Subtot2"].ToString()))
                    {
                        obj.Subtot2 = Convert.ToDecimal(ds.Tables[1].Rows[k]["Subtot2"].ToString());
                    }
                    else
                    {
                        obj.Subtot2 = 0;
                    }
                    //
                    // obj.Subtot2 = Convert.ToDecimal(ds.Tables[2].Rows[k]["Subtot2"].ToString());
                    if (!string.IsNullOrEmpty(ds.Tables[1].Rows[k]["Subtot2Qty"].ToString()))
                    {
                        obj.Subtot2Qty = Convert.ToDecimal(ds.Tables[1].Rows[k]["Subtot2Qty"].ToString());
                    }
                    else
                    {
                        obj.Subtot2Qty = 0;
                    }
                    obj.CSTPerc = Convert.ToDecimal(ds.Tables[1].Rows[k]["CSTPerc"].ToString());
                    obj.CSTPercQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["CSTPercQty"].ToString());
                    obj.DLP = Convert.ToDecimal(ds.Tables[1].Rows[k]["DLP"].ToString());
                    obj.DLPQty = Convert.ToDecimal(obj.DLP) * Convert.ToDecimal(obj.BaseUOMKG);

                    obj.CGST = Convert.ToDecimal(ds.Tables[1].Rows[k]["CGST"].ToString());
                    obj.SGST = Convert.ToDecimal(ds.Tables[1].Rows[k]["SGST"].ToString());
                    obj.IGST = Convert.ToDecimal(ds.Tables[1].Rows[k]["IGST"].ToString());
                    obj.UGST = Convert.ToDecimal(ds.Tables[1].Rows[k]["UGST"].ToString());

                    obj.CGSTQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["CGSTQty"].ToString());
                    obj.SGSTQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["SGSTQty"].ToString());
                    obj.IGSTQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["IGSTQty"].ToString());
                    obj.UGSTQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["UGSTQty"].ToString());

                    obj.CGSTValue = Convert.ToDecimal(ds.Tables[1].Rows[k]["CGSTValue"].ToString());
                    obj.SGSTValue = Convert.ToDecimal(ds.Tables[1].Rows[k]["SGSTValue"].ToString());
                    obj.IGSTValue = Convert.ToDecimal(ds.Tables[1].Rows[k]["IGSTValue"].ToString());
                    obj.UGSTValue = Convert.ToDecimal(ds.Tables[1].Rows[k]["UGSTValue"].ToString());

                    obj.CGSTValueQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["CGSTQtyValue"].ToString());
                    obj.SGSTValueQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["SGSTQtyValue"].ToString());
                    obj.IGSTValueQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["IGSTQtyValue"].ToString());
                    obj.UGSTValueQty = Convert.ToDecimal(ds.Tables[1].Rows[k]["UGSTQtyValue"].ToString());


                    list.Add(obj);


                }
            }
            catch (Exception)
            {

                throw;
            }





            return list;
        }

        public DataSet CheckOldPriceActivated(string DealerID)
        {
            DataSet ds = new DataSet();
            string sp_name = "Proc_MFPL_CheckOldPriceActivated";
            SqlParameter[] sparam = new SqlParameter[2];
            sparam[0] = new SqlParameter("@DealerID", DealerID);
            sparam[1] = new SqlParameter("@CreationDate", DateTime.Now);

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sparam);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public DataSet GetDealerStateID(PurchaseOrderDTO purchaseorderDTO)
        {
            DataSet ds = new DataSet();
            string sp_name = "Proc_MFPL_DealerStateID";
            SqlParameter[] sparam = new SqlParameter[1];
            sparam[0] = new SqlParameter("@UserID", purchaseorderDTO.UserID);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sparam);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public DataSet GetPurchaseOrderDetails(PurchaseOrderDTO purchaseorderDTO)
        {
            DataSet ds = new DataSet();
            string sp_name = "Proc_MFPLReviewPurchaseOrder";
            SqlParameter[] sparam = new SqlParameter[1];
            sparam[0] = new SqlParameter("@POID", purchaseorderDTO.PO);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sparam);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public DataSet GetItemPriceDetails(PurchaseOrderDTO purchaseorderDTO)
        {
            DataSet ds = new DataSet();
            string sp_name = "CEMS_Revamp_POListPrice_Web";
            SqlParameter[] sparam = new SqlParameter[1];
            sparam[0] = new SqlParameter("@ModelNo", purchaseorderDTO.ProdNo);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sparam);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public DataSet FillGrid(PurchaseOrderDTO purchaseorderDTO)
        {
            DataSet ds = new DataSet();
            string sp_name = "CEMS_Revamp_POListPrice_Web";
            SqlParameter[] sparam = new SqlParameter[1];
            sparam[0] = new SqlParameter("@ModelNo", purchaseorderDTO.ProdNo);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sparam);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }


        public DataSet FillPurchaseOrder(PurchaseOrderDTO purchaseorderDTO)
        {
            DataSet ds = new DataSet();
            string sp_name = "Proc_CEMS_PODetailsEdit";
            SqlParameter[] sparam = new SqlParameter[1];
            sparam[0] = new SqlParameter("@POID", purchaseorderDTO.purchaseNo);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sparam);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public DataSet GetPODetails1()
        {
            DataSet DatasetName = new DataSet();
            string sp_name = "Proc_CEMS_Revamp_POItems_Web";

            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, sp_name);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

        public DataSet GetVendorState()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select State,StateID from StateMaster";

            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return ds1;
        }

        public DataSet GetWarehouseState()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select StateID,DistrictID from WarehouseMaster";

            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return ds1;
        }

        public DataSet GetPONumber()
        {
            DataSet DatasetName = new DataSet();

            string strQuery = "SELECT POID FROM PurchaseOrder WHERE POID = (SELECT IDENT_CURRENT('PurchaseOrder'))";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {
                throw;
            }
            return DatasetName;
        }


        public DataSet GetDistrictName(PurchaseOrderDTO purchaseorderDTO)
        {
            string strQuery;
            DataSet ds1 = new DataSet();
            if (purchaseorderDTO.p == "")
            {
                strQuery = "select DistrictID,DistrictName from DistrictMaster where  IsActive=1 order by WhenEntered desc";
            }
            else
            {
                strQuery = "select DistrictID,DistrictName from DistrictMaster where StateID='" + purchaseorderDTO.p + "' and IsActive=1 order by WhenEntered desc";
            }
            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return ds1;
        }

        public DataSet GetSearchPO(PurchaseOrderDTO purchaseorderDTO)//string searchTearm1, string searchType1
        {
            DataSet dsUsers = new DataSet();
            string sp_name = "proc_CEMS_POSearch";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@searchTearm", purchaseorderDTO.searchTearm1);
            parameter[1] = new SqlParameter("@searchType", purchaseorderDTO.searchType1);

            try
            {

                dsUsers = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }
            return dsUsers;
        }

        public DataSet GetDivision()
        {
            DataSet ds1 = new DataSet();
            string Sp_Name = "Proc_CEMS_FillDivision";

            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, Sp_Name);

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return ds1;
        }

        public DataSet GetUOM()
        {
            DataSet DatasetName = new DataSet();
            string sp_name = "Proc_CEMSRevamp_UOMDetails";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);

            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

        public DataSet FillDropdown()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_CEMSRevamp_getPOPayment_IncoDropDown";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }

        public DataSet filldropdownRevisionNumber(PurchaseOrderDTO purchaseorderDTO)//string poNumber
        {
            DataSet DatasetName = new DataSet();
            string sp_name = "Proc_CEMS_GetPORevisionNumber";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@poNumber", purchaseorderDTO.PONumber);
            try
            {
                //DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, sp_name);
                DatasetName = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

        public DataSet GetPOReport()
        {
            DataSet ds1 = new DataSet();

            string sp_name = "Proc_CEMS_POReportMaster";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
            }
            catch (Exception)
            {
                throw;
            }

            return ds1;
        }

        public DataSet getWareHouse()
        {
            // throw new NotImplementedException();
            DataSet DatasetName = new DataSet();
            string sp_name = "Proc_CEMSRevamp_getWareHouseForTempGrid";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);


            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

        public DataSet GetPOReportSearch(PurchaseOrderDTO purchaseorderDTO)//string strVendor, string strPONumber, string StrStatus, string strFromDate, string strToDate
        {
            DataSet dsUsers = new DataSet();
            string sp_name = "Proc_CEMS_SearchPOFilter";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@VendorName", purchaseorderDTO.strVendor);
            parameter[1] = new SqlParameter("@FromDate", purchaseorderDTO.strFromDate);
            parameter[2] = new SqlParameter("@ToDate", purchaseorderDTO.strToDate);
            parameter[3] = new SqlParameter("@Status", purchaseorderDTO.StrStatus);
            parameter[4] = new SqlParameter("@PONO", purchaseorderDTO.strPONumber);
            //parameter[5] = new SqlParameter("@Header", Header);

            try
            {

                dsUsers = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }
            return dsUsers;
        }

        public DataSet getWareHouseforGrdRow(PurchaseOrderDTO purchaseorderDTO)//string p1, string p2, string p3
        {
            DataSet DatasetName = new DataSet();
            SqlParameter[] pram = new SqlParameter[3];
            pram[0] = new SqlParameter("@POnumber", purchaseorderDTO.p1);
            pram[1] = new SqlParameter("@PartNumber", purchaseorderDTO.p2);
            pram[2] = new SqlParameter("@PartDesc", purchaseorderDTO.p3);
            string sp_name = "Proc_CEMS_getWareHouseForTempGridRow";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, pram);


            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

        //public DataSet GetWHNoFORMFPL(string txtven)
        //{

        //    DataSet DatasetName = new DataSet();
        //    string sp_name = "Proc_CEMSRevamp_getWareHouseForMFPL";
        //    SqlParameter[] param = new SqlParameter[1];
        //    param[0] = new SqlParameter("@Vendorname", txtven);
        //    try
        //    {
        //        DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);


        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //    return DatasetName;
        //}


        public DataSet GetWHNo()
        {
            // throw new NotImplementedException();
            DataSet DatasetName = new DataSet();
            string sp_name = "Proc_CEMSRevamp_getWareHouseForTempGrid";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);


            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

        public ItemPriceDTO FindItemPrice(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType, int FactoryStateID, TransactionType transactionType, int customerId, int DealerID, string IsCFrom)//, PurchaseOrderType poType, BasePurchaseOrderType basePOType//int itemId, int dealerStateId, string priceGroup, int city, PurchaseOrderType poType, BasePurchaseOrderType basePOType
        {
            return GetItemInformation(modelId, dealerStateId, cityId, priceGroup, purchaseOrderType, FactoryStateID, transactionType, customerId, DealerID, IsCFrom);
        }

        private ItemPriceDTO GetItemInformation(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType, int FactoryStateID, TransactionType transactionType, int customerId, int DealerID, string IsCForm)
        {
            ItemPriceCalculation priceCalculation = new ItemPriceCalculation();
            try
            {

                DataSet dsCalculation = new DataSet();
                SqlParameter[] parameter = new SqlParameter[8];
                parameter[0] = new SqlParameter("@ItemID", modelId);
                parameter[1] = new SqlParameter("@DStateID", dealerStateId);
                parameter[2] = new SqlParameter("@Pricegroup", priceGroup);
                if (dealerStateId == 13)
                {
                    parameter[3] = new SqlParameter("@City", cityId);
                }
                else
                {
                    parameter[3] = new SqlParameter("@City", null);
                }
                parameter[4] = new SqlParameter("@PODate", DateTime.Now);
                parameter[5] = new SqlParameter("@DealerID", DealerID);
                parameter[6] = new SqlParameter("@CustomerID", customerId);
                parameter[7] = new SqlParameter("@IsCForm", IsCForm);
                dsCalculation = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_ItemPriceCalculation", parameter);

                //fill dto
                ItemPriceDTO itemPricedto = new ItemPriceDTO(dsCalculation);
                //calculate other prices
                priceCalculation.CalculateItemPrice(purchaseOrderType, itemPricedto, FactoryStateID, transactionType);
                return itemPricedto;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public DataSet InsertPurchaseOrderPriceDTL(PurchaseOrderDTO purchaseorderDTO)
        {
            DataSet result = new DataSet();
            string sp_name = "Proc_CEMSRevamp_InserPOItemPriceDetails";

            SqlParameter[] parameter = new SqlParameter[61];
            parameter[0] = new SqlParameter("@POID", purchaseorderDTO.PONumber);
            parameter[1] = new SqlParameter("@ModelID", purchaseorderDTO.ModelID);
            parameter[2] = new SqlParameter("@MRP", purchaseorderDTO.MRP);
            parameter[3] = new SqlParameter("@MRPQty", purchaseorderDTO.MRPQty);
            parameter[4] = new SqlParameter("@AbatementPercent", purchaseorderDTO.AbatementPercent);
            parameter[5] = new SqlParameter("@AbateValue", purchaseorderDTO.AbateValue);
            parameter[6] = new SqlParameter("@AbateValueQty", purchaseorderDTO.AbateValueQty);
            parameter[7] = new SqlParameter("@AbatementMRP", purchaseorderDTO.AbatementMRP);
            parameter[8] = new SqlParameter("@AbatementMRPQty", purchaseorderDTO.AbatementMRPQty);
            parameter[9] = new SqlParameter("@Basicprice", purchaseorderDTO.Basicprice);
            parameter[10] = new SqlParameter("@BasicpriceQty", purchaseorderDTO.BasicpriceQty);
            parameter[11] = new SqlParameter("@DiscountValuePercent", purchaseorderDTO.DiscountValuePercent);
            parameter[12] = new SqlParameter("@BPAD1", purchaseorderDTO.BPAD1);
            parameter[13] = new SqlParameter("@BPAD1Qty", purchaseorderDTO.BPAD1Qty);
            parameter[14] = new SqlParameter("@DiscountvalueINR", purchaseorderDTO.DiscountvalueINR);
            parameter[15] = new SqlParameter("@DiscountvalueINRQty", purchaseorderDTO.DiscountvalueINRQty);
            parameter[16] = new SqlParameter("@ExciseDuty", purchaseorderDTO.ExciseDuty);
            parameter[17] = new SqlParameter("@ExciseDuty1", purchaseorderDTO.ExciseDuty1);
            parameter[18] = new SqlParameter("@ExciseDuty1Qty", purchaseorderDTO.ExciseDuty1Qty);
            parameter[19] = new SqlParameter("@BPAD", purchaseorderDTO.BPAD);
            parameter[20] = new SqlParameter("@BPADQty", purchaseorderDTO.BPADQty);
            parameter[21] = new SqlParameter("@Freight", purchaseorderDTO.Freight);
            parameter[22] = new SqlParameter("@FreightQty", purchaseorderDTO.FreightQty);
            parameter[23] = new SqlParameter("@BPADEDF", purchaseorderDTO.BPADEDF);
            parameter[24] = new SqlParameter("@BPADEDFQty", purchaseorderDTO.BPADEDFQty);
            parameter[25] = new SqlParameter("@LocalVat", purchaseorderDTO.LocalVat);
            parameter[26] = new SqlParameter("@vat", purchaseorderDTO.vat);
            parameter[27] = new SqlParameter("@vatQty", purchaseorderDTO.vatQty);
            parameter[28] = new SqlParameter("@Subtotal", purchaseorderDTO.Subtotal);
            parameter[29] = new SqlParameter("@SubtotalQty", purchaseorderDTO.SubtotalQty);
            parameter[30] = new SqlParameter("@OtherTax", purchaseorderDTO.OtherTax);
            parameter[31] = new SqlParameter("@OtherTax1", purchaseorderDTO.OtherTax1);
            parameter[32] = new SqlParameter("@OtherTax1Qty", purchaseorderDTO.OtherTax1Qty);
            parameter[33] = new SqlParameter("@E1Commission", purchaseorderDTO.E1Commission);
            parameter[34] = new SqlParameter("@E1CommissionPer", purchaseorderDTO.E1CommissionPer);
            parameter[35] = new SqlParameter("@E1CommissionPerQty", purchaseorderDTO.E1CommissionPerQty);
            parameter[36] = new SqlParameter("@Subtot2", purchaseorderDTO.Subtot2);
            parameter[37] = new SqlParameter("@Subtot2Qty", purchaseorderDTO.Subtot2Qty);
            parameter[38] = new SqlParameter("@CSTPerc", purchaseorderDTO.CSTPerc);
            parameter[39] = new SqlParameter("@CST", purchaseorderDTO.CST);
            parameter[40] = new SqlParameter("@CSTPercQty", purchaseorderDTO.CSTPercQty);
            parameter[41] = new SqlParameter("@DLP", purchaseorderDTO.DLP);
            parameter[42] = new SqlParameter("@POItemID", purchaseorderDTO.POItemID);
            parameter[43] = new SqlParameter("@POItemPriceId", purchaseorderDTO.POItemPriceID);
            parameter[44] = new SqlParameter("@ExcelDownLoadStatus", null);

            parameter[45] = new SqlParameter("@CGST", purchaseorderDTO.CGST);
            parameter[46] = new SqlParameter("@SGST", purchaseorderDTO.SGST);
            parameter[47] = new SqlParameter("@IGST", purchaseorderDTO.IGST);
            parameter[48] = new SqlParameter("@UGST", purchaseorderDTO.UGST);

            parameter[49] = new SqlParameter("@CGSTValue", purchaseorderDTO.CGSTValue);
            parameter[50] = new SqlParameter("@SGSTValue", purchaseorderDTO.SGSTValue);
            parameter[51] = new SqlParameter("@IGSTValue", purchaseorderDTO.IGSTValue);
            parameter[52] = new SqlParameter("@UGSTValue", purchaseorderDTO.UGSTValue);

            parameter[53] = new SqlParameter("@CGSTQty", purchaseorderDTO.CGSTQty);
            parameter[54] = new SqlParameter("@SGSTQty", purchaseorderDTO.SGSTQty);
            parameter[55] = new SqlParameter("@IGSTQty", purchaseorderDTO.IGSTQty);
            parameter[56] = new SqlParameter("@UGSTQty", purchaseorderDTO.UGSTQty);

            parameter[57] = new SqlParameter("@CGSTQtyValue", purchaseorderDTO.CGSTValueQty);
            parameter[58] = new SqlParameter("@SGSTQtyValue", purchaseorderDTO.SGSTValueQty);
            parameter[59] = new SqlParameter("@IGSTQtyValue", purchaseorderDTO.IGSTValueQty);
            parameter[60] = new SqlParameter("@UGSTQtyValue", purchaseorderDTO.UGSTValueQty);
            try
            {
                result = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }

        public DataSet getDealersPaymentTerms(string dealerId)
        {
            DataSet DatasetName = new DataSet();
            string sp_name = "Proc_MFPL_GetDealersPaymentTerms";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@dealerId", dealerId);
            try
            {
                //DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, sp_name);
                DatasetName = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

        public DataSet GetIsCform(string dealerId)
        {
            DataSet DatasetName = new DataSet();
            string sp_name = "Proc_MFPL_GetCFormStatus";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@dealerId", dealerId);
            try
            {
                //DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, sp_name);
                DatasetName = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
            //throw new NotImplementedException();
        }

        public DataSet fillReasonforRejection()
        {
            DataSet DatasetName = new DataSet();
            string sp_name = "MFPL_Get_ReasonForPORejection";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);


            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
            // throw new NotImplementedException();
        }

        public DataSet InsertPurchaseOrderHDR(PurchaseOrderDTO purchaseorderDTO)
        {
            DataSet result = new DataSet();
            string sp_name = "Proc_CEMSRevamp_PurchaseOrder";

            SqlParameter[] parameter = new SqlParameter[20];

            parameter[0] = new SqlParameter("@POTypeID", purchaseorderDTO.POTypeID);
            parameter[1] = new SqlParameter("@VendorID", purchaseorderDTO.VendorID);
            parameter[2] = new SqlParameter("@POOrgID", purchaseorderDTO.POOrgID);
            parameter[3] = new SqlParameter("@TotalPrice", purchaseorderDTO.TotalPrice);
            parameter[4] = new SqlParameter("@POStatusID", purchaseorderDTO.POStatusID);
            parameter[5] = new SqlParameter("@POCuurentDate", purchaseorderDTO.POCuurentDate);
            parameter[6] = new SqlParameter("@PaymentTerm", purchaseorderDTO.PaymentTermID);
            parameter[7] = new SqlParameter("@incoterm", purchaseorderDTO.incotermID);
            parameter[8] = new SqlParameter("@RevNumber", purchaseorderDTO.RevisionNumber);
            parameter[9] = new SqlParameter("@DealerID", purchaseorderDTO.DealerID);
            parameter[10] = new SqlParameter("@DocumentType", "100");
            parameter[11] = new SqlParameter("@FLAG", "I");
            parameter[12] = new SqlParameter("@POID", purchaseorderDTO.POID);
            parameter[13] = new SqlParameter("@ExcelDownLoadStatus", purchaseorderDTO.PODownloadStatusId);
            parameter[14] = new SqlParameter("@DeliveryDate", purchaseorderDTO.DeliveryDate);
            parameter[15] = new SqlParameter("@IsCForm", purchaseorderDTO.IsCForm);
            parameter[16] = new SqlParameter("@UserId", purchaseorderDTO.UserID);
            parameter[17] = new SqlParameter("@FreeOfCharge", purchaseorderDTO.FreeOfCharge);
            parameter[18] = new SqlParameter("@ShiptoID", purchaseorderDTO.ShiptoID);
            parameter[19] = new SqlParameter("@FactoryStateID", purchaseorderDTO.factoryStateId);
            try
            {
                result = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }

        public DataSet InsertPurchaseOrderDTL(PurchaseOrderDTO purchaseorderDTO)
        {
            DataSet result = new DataSet();
            string sp_name = "Proc_CEMSMFPL_InserPOParts";

            SqlParameter[] parameter = new SqlParameter[16];
            parameter[0] = new SqlParameter("@POID", purchaseorderDTO.POID);
            parameter[1] = new SqlParameter("@ModelID", purchaseorderDTO.ModelID);
            parameter[2] = new SqlParameter("@ItemPrice", purchaseorderDTO.ItemPrice);
            parameter[3] = new SqlParameter("@Qty", purchaseorderDTO.Qty);
            parameter[4] = new SqlParameter("@UOMID", purchaseorderDTO.UOMID);
            parameter[5] = new SqlParameter("@RevisionNo", purchaseorderDTO.RevisionNumber);
            parameter[6] = new SqlParameter("@StatusID", purchaseorderDTO.POStatusID);
            parameter[7] = new SqlParameter("@FLAG", "I");
            parameter[8] = new SqlParameter("@POItemId", purchaseorderDTO.POItemID);
            parameter[9] = new SqlParameter("@ExcelDownLoadStatus", purchaseorderDTO.POItemDownloadStatusId);
            parameter[10] = new SqlParameter("@DeliveryDate", purchaseorderDTO.ItemDeliveryDate);
            parameter[11] = new SqlParameter("@ItemStatusID", purchaseorderDTO.POItemStatusId);
            parameter[12] = new SqlParameter("@FreeOfCharge", purchaseorderDTO.FreeOfCharge);
            parameter[13] = new SqlParameter("@IsActive", purchaseorderDTO.IsActive);
            parameter[14] = new SqlParameter("@ReasonOfRejection", purchaseorderDTO.ReasonOfRejection);
            parameter[15] = new SqlParameter("@SAPItemNo", purchaseorderDTO.SAPItemNo);

            try
            {
                result = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }

        public DataSet GetItemDataForEdit(PurchaseOrderDTO purchaseorderDTO)//string searchTearm1, string searchType1
        {
            DataSet dsUsers = new DataSet();
            string sp_name = "Proc_CEMS_PODetailsEdit";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@POID", purchaseorderDTO.Model);

            try
            {

                dsUsers = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            }
            catch (Exception)
            {

                throw;
            }
            return dsUsers;
        }

        public DataSet fillCustomer(PurchaseOrderDTO purchaseorderDTO, String POType)
        {
            DataSet dsUsers = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@dealerId", purchaseorderDTO.DealerID);
            param[1] = new SqlParameter("@POType", POType);
            string sp_name = "Proc_CEMSRevamp_getE1CusytomerForDealers";
            try
            {
                dsUsers = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param);


            }
            catch (Exception)
            {

                throw;
            }
            return dsUsers;

        }

        public int DeleteItemFromPurchaseOrder(string POID, string pOItemID, string pOItemPriceId)
        {
            int result = 0;

            string CommandString = "Proc_MFPL_DeletePOItems";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@POID", POID);
            param[1] = new SqlParameter("@POItemId", pOItemID);
            param[2] = new SqlParameter("@POItemPriceId", pOItemPriceId);
            try
            {
                result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, param);
            }

            catch

            {
                throw;
            }

            return result;
            //throw3 new NotImplementedException();
        }

        public DataSet CheckItemUnderPriceChange(string id)
        {
            DataSet ds = new DataSet();
            string CommandString = "PROC_MFPL_CheckItemUnderPriceChange";
            SqlParameter[] parm = new SqlParameter[1];
            parm[0] = new SqlParameter("@ItemId", id);
            try
            {

                ds = DBConnection.ExecuteDataSetSPDB(CommandString, parm);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet GetSalesQuantityForConversion(string POUOM, string ItemId, int DealerStateId)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_GetConvertedUnitOfMeasure";
            SqlParameter[] parm = new SqlParameter[3];
            parm[0] = new SqlParameter("@SalesUOM", Convert.ToInt32(POUOM));
            parm[1] = new SqlParameter("@ItemId", Convert.ToInt32(ItemId));
            parm[2] = new SqlParameter("@DealerStateId", DealerStateId);

            try
            {
                //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandString, parm);
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, parm);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;

            // throw new NotImplementedException();
        }

        public ItemPriceDTO FindItemOldPrice(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType, int FactoryStateID, TransactionType transactionType, int customerId, int DealerID, string IsCFrom)//, PurchaseOrderType poType, BasePurchaseOrderType basePOType//int itemId, int dealerStateId, string priceGroup, int city, PurchaseOrderType poType, BasePurchaseOrderType basePOType
        {
            return GetItemOldPriceInformation(modelId, dealerStateId, cityId, priceGroup, purchaseOrderType, FactoryStateID, transactionType, customerId, DealerID, IsCFrom);
        }

        private ItemPriceDTO GetItemOldPriceInformation(int modelId, int dealerStateId, int cityId, string priceGroup, PurchaseOrderType purchaseOrderType, int FactoryStateID, TransactionType transactionType, int customerId, int DealerID, string IsCForm)
        {
            ItemPriceCalculation priceCalculation = new ItemPriceCalculation();
            try
            {

                DataSet dsCalculation = new DataSet();
                SqlParameter[] parameter = new SqlParameter[8];
                parameter[0] = new SqlParameter("@ItemID", modelId);
                parameter[1] = new SqlParameter("@DStateID", dealerStateId);
                parameter[2] = new SqlParameter("@Pricegroup", priceGroup);
                if (dealerStateId == 13)
                {
                    parameter[3] = new SqlParameter("@City", cityId);
                }
                else
                {
                    parameter[3] = new SqlParameter("@City", null);
                }
                parameter[4] = new SqlParameter("@PODate", DateTime.Now);
                parameter[5] = new SqlParameter("@DealerID", DealerID);
                parameter[6] = new SqlParameter("@CustomerID", customerId);
                parameter[7] = new SqlParameter("@IsCForm", IsCForm);
                dsCalculation = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_ItemOldPriceCalculation", parameter);

                //fill dto
                ItemPriceDTO itemPricedto = new ItemPriceDTO(dsCalculation);
                //calculate other prices
                priceCalculation.CalculateItemPrice(purchaseOrderType, itemPricedto, FactoryStateID, transactionType);
                return itemPricedto;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public string GetCustomerStateID(int customerId)
        {
            string CustomerStateID = "";
            try
            {
                DataSet dsUsers = new DataSet();
                string CommandString = "select Region from CustomerMaster where CustomerID=" + customerId;
                dsUsers = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
                if (Common.IsValidDataSet(dsUsers))
                {
                    CustomerStateID = dsUsers.Tables[0].Rows[0]["Region"].ToString();
                }
            }
            catch (Exception)
            {

                throw;
            }
            
            return CustomerStateID;
        }
    }
}

