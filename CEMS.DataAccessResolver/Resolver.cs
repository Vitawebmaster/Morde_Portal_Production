using CEMS.DataAccess;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DataAccessResolver
{
    public class Resolver
    {
        public IPOReplinishmentDataAccess ResolvePOReplinishmentDataAccess()
        {
            IPOReplinishmentDataAccess pOReplinishmentDataAccess = new POReplinishmentDataAccess();
            return pOReplinishmentDataAccess;
        }

        public ILoginDataAccess ResolveLoginDataAccess()
        {
            ILoginDataAccess loginDataAccess = new LoginDataAccess();
            return loginDataAccess;
        }

        public ISalesOrderCreationDataAccess ResolveSalesOrderCreationDataAccess()
        {
            ISalesOrderCreationDataAccess salesOrderCreationDataAccess = new SalesOrderCreationDataAccess();
            return salesOrderCreationDataAccess;
        }

        public IIncoTermsDataAccess ResolveIncoTermsDataAccess()
        {
            IIncoTermsDataAccess incoturmDataAccess = new IncoTermsDataAccess();
            return incoturmDataAccess;
        }

        public IpurchaseOrderDataAccess ResolverPurchaseOrderDataAccess()
        {
            IpurchaseOrderDataAccess purchaseOrderDataAccess = new PurchaseOrderDataAccess();
            return purchaseOrderDataAccess;
        }

        //public IPaymentTermsDataAccess ResolvePaymentTermsDataAccess()
        //{
        //    IPaymentTermsDataAccess ipaymentTermsBusinessComponent = new PaymentTermsDataAccess();
        //    return ipaymentTermsBusinessComponent;
        //}


        //public IBuilMasterDataAccess ResolveBuilMasterDataAccess()
        //{
        //    IBuilMasterDataAccess ibuilMasterDataAccess = new BuildMasterDataAccess();
        //    return ibuilMasterDataAccess;
        //}

        public IRoleMasterDataAccess resolverRoleMasterDataAccess()
        {
            IRoleMasterDataAccess irolemasterDataAccess = new RoleMasterDataAccess();
            return irolemasterDataAccess;
        }

        public IWareHouseMasterDataAccess resolverWareHouseMasterDataAccess()
        {
            IWareHouseMasterDataAccess iWareHouseDataAccess = new WareHouseMasterDataAccess();
            return iWareHouseDataAccess;
        }

        public ICreateDeliveryDataAccess ResolveCreateDeliveryDataAccess()
        {
            ICreateDeliveryDataAccess icreatedeliverydataaccess = new CreateDeliveryDataAccess();
            return icreatedeliverydataaccess;
        }

        public IGoodsIssueDataAccess ResolveGoodsIssueDataAccess()
        {
            IGoodsIssueDataAccess igoodsIssueDataAccess = new GoodsIssueDataAccess();
            return igoodsIssueDataAccess;
        }

        public ISalesOrderBillingDataAccess ResolveSalesOrderBillingDataAccess()
        {
            ISalesOrderBillingDataAccess isalesorderbillingDataAccess = new SalesOrderBillingDataAccess();
            return isalesorderbillingDataAccess;
        }

        public IDealerMaster2DataAccess ResolverDealerMaster2DataAccess()
        {
            IDealerMaster2DataAccess idealermaster2dataaccess = new DealerMaster2DataAccess();
            return idealermaster2dataaccess;
        }

        public ITaxTypeMasterDataAccess resolverTaxTypeMasterDataAccess()
        {
            ITaxTypeMasterDataAccess taxTypeMasterDataAccess = new TaxTypeMasterDataAccess();
            return taxTypeMasterDataAccess;
        }

        public ICustomerMasterDataAccess ResolveCustomerMasterDataAccess()
        {
            ICustomerMasterDataAccess customermasterDataAccess = new CustomerMasterDataAccess();
            return customermasterDataAccess;
        }


        public IRegionMasterDataAccess resolverRegionMasterDataAccess()
        {
            IRegionMasterDataAccess regionMasterDataAccess = new RegionMasterDataAccess();
            return regionMasterDataAccess;
        }

        public IExpenseApproveRejectDataAccess resolveExpenseApproveRejectDataAccess()
        {
            IExpenseApproveRejectDataAccess iexpenceAproverejectDataAccess = new ExpenseApproveRejectDataAccess();
            return iexpenceAproverejectDataAccess;
        }

        public IAdvanceRequestDataAccess resolveAdvanceRequestDataAccess()
        {
            IAdvanceRequestDataAccess advanceRequestDataAccess = new AdvanceRequestDataAccess();
            return advanceRequestDataAccess;
        }

        public IAdvanseRequestApproveRejectDataAccess resolveAdvanseRequestApproveRejectDataAccess()
        {
            IAdvanseRequestApproveRejectDataAccess advanseRequestApproveRejectDataAccess = new AdvanseRequestApproveRejectDataAccess();
            return advanseRequestApproveRejectDataAccess;
        }

        public IAdavaceRequestPaymentStatusDataAccess resolveAdavaceRequestPaymentStatusDataAccess()
        {
            IAdavaceRequestPaymentStatusDataAccess AdavaceRequestPaymentStatusDataAccess = new AdavaceRequestPaymentStatusDataAccess();
            return AdavaceRequestPaymentStatusDataAccess;
        }

        public IMyLeaveRequestDataAccess resolveMyLeaveRequestDataAccess()
        {
            IMyLeaveRequestDataAccess myLeaveRequestDataAccess = new MyLeaveRequestDataAccess();
            return myLeaveRequestDataAccess;
        }

        public IMyExpenseDataAccess ResolveMyExpenseDataAccess()
        {
            IMyExpenseDataAccess myExpenceDataAccess = new MyExpenseDataAccess();
            return myExpenceDataAccess;
        }

        public ILeave_ApplicationDataAccess resolveLeave_ApplicationDataAccess()
        {
            ILeave_ApplicationDataAccess leave_ApplicationDataAccess = new Leave_ApplicationDataAccess();
            return leave_ApplicationDataAccess;
        }

        public IAssignLeaveDataAccess ResolveAssignLeaveDataAccess()
        {
            IAssignLeaveDataAccess assignLeaveDataAccess = new AssignLeaveDataAccess();
            return assignLeaveDataAccess;
        }

        //////13/12

        public ILeaveBalanceDataAccess ResolveLeaveBalanceDataAccess()
        {
            ILeaveBalanceDataAccess leaveBalanceDataAccess = new LeaveBalanceDataAccess();
            return leaveBalanceDataAccess;
        }

        public IAdminLeaveDataAccess ResolverAdminLeaveDataAccess()
        {
            IAdminLeaveDataAccess adminLeaveDataAccess = new AdminLeaveDataAccess();
            return adminLeaveDataAccess;
        }

        public IAdminAddHolidayDataAccess ResolverAdminAddHolidayDataAccess()
        {
            IAdminAddHolidayDataAccess adminAddHolidayDataAccess = new AdminAddHolidayDataAccess();
            return adminAddHolidayDataAccess;
        }

        public ILeave_ApprovalDataAccess ResolverLeave_ApprovalDataAccess()
        {
            ILeave_ApprovalDataAccess leave_ApprovalDataAccess = new Leave_ApprovalDataAccess();
            return leave_ApprovalDataAccess;
        }

        public IProductMasterDataAccess ResolverProductMasterDataAccess()
        {
            IProductMasterDataAccess preseneter = new ProductMasterDataAccess();
            return preseneter;
        }

        public IPaymentTermsDataAccess ResolvePaymentTermsDataAccess()
        {
            IPaymentTermsDataAccess ipaymentTermsBusinessComponent = new PaymentTermsDataAccess();
            return ipaymentTermsBusinessComponent;
        }


        //public IBuilMasterDataAccess ResolveBuilMasterDataAccess()
        //{
        //    IBuilMasterDataAccess ibuilMasterDataAccess = new BuildMasterDataAccess();
        //    return ibuilMasterDataAccess;
        //}

        public IRoleMasterDataAccess ResolverRoleMasterDataAccess()
        {
            IRoleMasterDataAccess preseneter = new RoleMasterDataAccess();
            return preseneter;
        }

        public ITaxTypeMasterDataAccess ResolverTaxTypeMasterDataAccess()
        {
            ITaxTypeMasterDataAccess preseneter = new TaxTypeMasterDataAccess();
            return preseneter;
        }

        public IWareHouseMasterDataAccess ResolverWareHouseMasterDataAccess()
        {
            IWareHouseMasterDataAccess preseneter = new WareHouseMasterDataAccess();
            return preseneter;
        }

        public IUOMMasterDataAccess ResolverUOMMasterDataAccess()
        {
            IUOMMasterDataAccess preseneter = new UOMMasterDataAccess();
            return preseneter;
        }

        public ICreditNoteDataAccess ResolverCreditNoteDataAccess()
        {
            ICreditNoteDataAccess preseneter = new CreditNoteDataAccess();
            return preseneter;
        }

        public IDebitNoteDataAccess ResolverDebitNoteDataAccess()
        {
            IDebitNoteDataAccess preseneter = new DebitNoteDataAccess();
            return preseneter;
        }

        public IStockListingDataAccess ResolverStockListingDataAccess()
        {
            IStockListingDataAccess preseneter = new StockListingDataAccess();
            return preseneter;
        }

        public IStockDisplayDataAccess ResolverStockDisplayDataAccess()
        {
            IStockDisplayDataAccess preseneter = new StockDisplayDataAccess();
            return preseneter;
        }

        public IStockDispositionRequestDataAccess ResolverStockDispositionRequestDataAccess()
        {
            IStockDispositionRequestDataAccess preseneter = new StockDispositionRequestDataAccess();
            return preseneter;
        }

        public IPhysicalInventoryDataAccess ResolverPhysicalInventoryDataAccess()
        {
            IPhysicalInventoryDataAccess preseneter = new PhysicalInventoryDataAccess();
            return preseneter;
        }

        public IPhysicalInventoryCountDataAccess ResolverPhysicalInventoryCountDataAccess()
        {
            IPhysicalInventoryCountDataAccess preseneter = new PhysicalInventoryCountDataAccess();
            return preseneter;
        }

        public IPhysicalInventoryApprovalDataAccess ResolverPhysicalInventoryApprovalDataAccess()
        {
            IPhysicalInventoryApprovalDataAccess preseneter = new PhysicalInventoryApprovalDataAccess();
            return preseneter;
        }

        public IExpMgmntAdminDataAccess ResolverExpMgmntAdminDataAccess()
        {
            IExpMgmntAdminDataAccess expMgmntAdminDataAccess = new ExpMgmntAdminDataAccess();
            return expMgmntAdminDataAccess;
        }

        public ICreateExpenseReportDataAccess ResolverCreateExpenseReportDataAccess()
        {
            ICreateExpenseReportDataAccess createExpenseReportDataAccess = new CreateExpenseReportDataAccess();
            return createExpenseReportDataAccess;
        }

        public ISampleRequestDataAccess ResolverSampleRequestDataAccess()
        {
            ISampleRequestDataAccess sampleRequestDataAccess = new SampleRequestDataAccess();
            return sampleRequestDataAccess;
        }

        public IAccessModuleMasterDataAccess ResolverAccessModuleMasterDataAccess()
        {
            IAccessModuleMasterDataAccess accessModuleMasterDataAccess = new AccessModuleMasterDataAccess();
            return accessModuleMasterDataAccess;
        }

        public IGoodsReceiptReversalDataAccess ResolverGoodsReceiptReversalDataAccess()
        {
            IGoodsReceiptReversalDataAccess goodsReceiptReversalDataAccess = new GoodsReceiptReversalDataAccess();
            return goodsReceiptReversalDataAccess;
        }

        public ISOPaymentDataAccess ResolverSOPaymentDataAccess()
        {
            ISOPaymentDataAccess soPaymentDataAccess = new SOPaymentDataAccess();
            return soPaymentDataAccess;
        }

        public IGoodsIssueReversalDataAccess ResolverGoodsIssueReversalDataAccess()
        {
            IGoodsIssueReversalDataAccess goodsIssueReversalDataAccess = new GoodsIssueReversalDataAccess();
            return goodsIssueReversalDataAccess;
        }

        public IGoodsReceiptDataAccess ResolverGoodsReceiptDataAccess()
        {
            IGoodsReceiptDataAccess goodsReceiptDataAccess = new GoodsReceiptDataAccess();
            return goodsReceiptDataAccess;
        }

        public IMRPDataAccess ResolverMRPDataAccess()
        {
            IMRPDataAccess mrpDataAccess = new MRPDataAccess();
            return mrpDataAccess;
        }

        public ICSTDataAccess ResolverCSTDataAccess()
        {
            ICSTDataAccess cstDataAccess = new CSTDataAccess();
            return cstDataAccess;
        }

        public IBasicPriceDataAccess ResolverBasicPriceDataAccess()
        {
            IBasicPriceDataAccess basicPriceDataAccess = new BasicPriceDataAccess();
            return basicPriceDataAccess;
        }

        public IFreightDataAccess ResolverFreightDataAccess()
        {
            IFreightDataAccess freightDataAccess = new FreightDataAccess();
            return freightDataAccess;
        }

        public IOtherTaxesDataAccess ResolverOtherTaxesDataAccess()
        {
            IOtherTaxesDataAccess otherTaxesDataAccess = new OtherTaxesDataAccess();
            return otherTaxesDataAccess;
        }

        public IDealerMarginMasterDataAccess ResolverDealerMarginMasterDataAccess()
        {
            IDealerMarginMasterDataAccess dealerMarginMasterDataAccess = new DealerMarginMasterDataAccess();
            return dealerMarginMasterDataAccess;
        }

        public ILocalVatDataAccess ResolverLocalVatDataAccess()
        {
            ILocalVatDataAccess localVatDataAccess = new LocalVatDataAccess();
            return localVatDataAccess;
        }

        public IUserMasterDataAccess resolverUserMasterDataAccess()
        {
            IUserMasterDataAccess userMasterDataAccess = new UserMasterDataAccess();
            return userMasterDataAccess;
        }

        public INumberRangeDataAccess ResolverNumberRangeDataAccess()
        {
            INumberRangeDataAccess numberRangeDataAccess = new NumberRangeDataAccess();
            return numberRangeDataAccess;
        }

        public IReasonMasterDataAccess ResolverReasonMasterDataAccess()
        {
            IReasonMasterDataAccess reasonMasterDataAccess = new ReasonMasterDataAccess();
            return reasonMasterDataAccess;
        }

        public IGoodsReceiptDataAccess ResolveGoodsReceiptDataAccess()
        {
            IGoodsReceiptDataAccess goodsReceiptDataAccess = new GoodsReceiptDataAccess();
            return goodsReceiptDataAccess;
        }

        public IStateMasterDataAccess ResolverStateMasterDataAccess()
        {
            IStateMasterDataAccess stateMasterDataAccess = new StateMasterDataAccess();
            return stateMasterDataAccess;
        }

        public IPurchaseOrderListDataAccess ResolverPurchaseOrderListDataAccess()
        {
            IPurchaseOrderListDataAccess purchaseOrderListDataAccess = new PurchaseOrderListDataAccess();
            return purchaseOrderListDataAccess;
        }

        public IStockDispositionApproveDataAccess ResolverstockdispositionApproveDataAccess()
        {
            IStockDispositionApproveDataAccess stockdispositionApproveDataAccess = new StockDispositionApproveDataAccess();
            return stockdispositionApproveDataAccess;
        }
        public ISampleApprovalDataAccess ResolversampleApprovalDataAccess()
        {
            ISampleApprovalDataAccess sampleApprovalDataAccess = new SampleApprovalDataAccess();
            return sampleApprovalDataAccess;
        }
        public IStockMovementDataAccess ResolvestockMovementDataAccess()
        {
            IStockMovementDataAccess stockMovementDataAccess = new StockMovementDataAccess();
            return stockMovementDataAccess;
        }
     
        public IPOPaymentDataAccess ResolverPOPaymentDataAccess()
        {
            IPOPaymentDataAccess poPaymentDataAccess = new POPaymentDataAccess();
            return poPaymentDataAccess;
        }

        public IsalesOrderListDataAccess ResolverSalesOrderListDataAccess()
        {
            IsalesOrderListDataAccess soListDataAccess = new SalesOrderListDataAccess();
            return soListDataAccess;
        }
        public IUOMConversionDataAccess ResolverUOMConversionDataAccess()
        {
            IUOMConversionDataAccess uomConversionDataAccess = new UOMConversionDataAccess();
            return uomConversionDataAccess;
        }

        public ICRCCUSTGROUPDataAccess ResolverCRCCUSTGROUPDataAccess()
        {
            ICRCCUSTGROUPDataAccess cRCCUSTGROUPDataAccess = new CRCCUSTGROUPDataAccess();
            return cRCCUSTGROUPDataAccess;
        }
        public ISEGMENTDataAccess ResolverSEGMENTDataAccess()
        {
            ISEGMENTDataAccess sEGMENTDataAccess = new SEGMENTDataAccess();
            return sEGMENTDataAccess;
        }

        public ISEGMENT2DataAccess ResolverSEGMENT2DataAccess()
        {
            ISEGMENT2DataAccess sEGMENT2DataAccess = new SEGMENT2DataAccess();
            return sEGMENT2DataAccess;
        }
        //ResolverTransportTypeDataAccess()

        public IDesingationDataAccess ResovlerDesingationDataAccess()
        {
            IDesingationDataAccess designationDataAccess = new DesignationDataAccess();
            return designationDataAccess;
        }

        public IMonthlyEntitlementsDataAccess ResolverMonthlyEntitlementsDataAccess()
        {
            IMonthlyEntitlementsDataAccess monthlyEntitlementDataAccess = new MonthlyEntitlementsDataAccess();
            return monthlyEntitlementDataAccess;
        }
        public ITransportTypeDataAccess ResolverTransportTypeDataAccess()
        {
            ITransportTypeDataAccess transportTypeDataAccess = new TransportTypeDataAccess();
            return transportTypeDataAccess;
        }

        public ICustomerTypeDataAccess ResolverCustomerTypeDataAccess()
        {
            ICustomerTypeDataAccess customerTypeDataAccess = new CustomerTypeDataAccess();
            return customerTypeDataAccess;
        }

        public IDiscountMatrixMasterDataAccess ResolverDiscountMatrixMasterDataAccess()
        {
            IDiscountMatrixMasterDataAccess discountMatrixMasterDataAccess = new DiscountMatrixMasterDataAccess();
            return discountMatrixMasterDataAccess;
        }

        public IPriceGroupDataAccess ResolverPriceGroupDataAccess()
        {
            IPriceGroupDataAccess discountMatrixMasterDataAccess = new PriceGroupDataAccess();
            return discountMatrixMasterDataAccess;
        }
        public ICustomerGroupDataAccess ResolverCustomerGroupDataAccess()
        {
            ICustomerGroupDataAccess customerGroupDataAccess = new CustomerGroupDataAccess();
            return customerGroupDataAccess;
        }
        public IIndustryTypeDataAccess ResolverIndustryTypeDataAccess()
        {
            IIndustryTypeDataAccess industryTypeDataAccess = new IndustryTypeDataAccess();
            return industryTypeDataAccess;
        }
        public ICityTypeDataAccess ResolveCityTypeDataAccess()
        {
            ICityTypeDataAccess cityTypeDataAccess = new CityTypeDataAccess();
            return cityTypeDataAccess;
        }

        public ILodingTypeDataAccess ResolveLodingTypeDataAccess()
        {
            ILodingTypeDataAccess lodingTypeDataAccess = new LodingTypeDataAccess();
            return lodingTypeDataAccess;
        }
        public ILodgingLimitsDataAccess ResolveLodgingLimitsDataAccess()
        {
            ILodgingLimitsDataAccess lodgingLimitsDataAccess = new LodgingLimitsDataAccess();
            return lodgingLimitsDataAccess;
        }

        public IFoodLimitsDataAccess ResolveFoodLimitsDataAccess()
        {
            IFoodLimitsDataAccess foodLimitsDataAccess = new FoodLimitsDataAccess();
            return foodLimitsDataAccess;
        }

        public IModeofTransferDataAccess ResolveModeofTransferDataAccess()
        {
            IModeofTransferDataAccess modeofTransferDataAccess = new ModeofTransferDataAccess();
            return modeofTransferDataAccess;
        }

        public ITourTypeDataAccess ResolverTypeTourDataAccess()
        {
            ITourTypeDataAccess tourTypeDataAccess = new TourTypeDataAccess();
            return tourTypeDataAccess;
        }

        public IMonthlyEntitleMentLimitsDataAccess ResolverMonthlyEntitleMentLimitsDataAccess()
        {
            MonthlyEntitleMentLimitsDataAccess monthlyEntitleMentLimitsDataAccess = new MonthlyEntitleMentLimitsDataAccess();
            return monthlyEntitleMentLimitsDataAccess;
        }
        public IDesingationDataAccess ResovlerDesignationDataAccess()
        {
            IDesingationDataAccess desingationDataAccess = new DesignationDataAccess();
            return desingationDataAccess;
        }

        public ITourLimitsDataAccess ResovlerTourLimitsDataAccess()
        {
            ITourLimitsDataAccess tourLimitsDataAccess = new TourLimitsDataAccess();
            return tourLimitsDataAccess;
        }
        public IFunctionalTeamDataAccess ResolverFunctionalTeamDataAccess()
        {
            IFunctionalTeamDataAccess functionalTeamDataAccess = new FunctionalTeamDataAccess();
            return functionalTeamDataAccess;
        }
        public ICompOffDataAccess ResolverCompOffDataAccess()
        {
            ICompOffDataAccess compOffDataAccess = new CompOffDataAccess();
            return compOffDataAccess;
        }
        public IDealerPOPaymentDataAccess ResolverDealerPOPaymentDataAccess()
        {
            IDealerPOPaymentDataAccess dealerPOPaymentDataAccess = new DealerPOPaymentDataAccess();
            return dealerPOPaymentDataAccess;
        }
        public IClaimsDataAccess ResolveClaimsDataAccess()
        {
            IClaimsDataAccess loginDataAccess = new ClaimsDataAccess();
            return loginDataAccess;
        }

        public ICustomerReturnDataAccess ResolverCustomerReturnDataAccess()
        {
            ICustomerReturnDataAccess customerReturnDataAccess = new CustomerReturnDataAccess();
            return customerReturnDataAccess;
        }

        public IBasicSalesPriceDataAccess ResolverBasicSalesPriceDataAccess()
        {
            IBasicSalesPriceDataAccess basicSalesPriceDataAccess = new BasicSalesPriceDataAccess();
            return basicSalesPriceDataAccess;
        }

        public IDealerDiscountMatrixDataAccess ResolverDealerDiscountMatrixDataAccess()//ResolverDealerE1MarginDataAccess
        {
            IDealerDiscountMatrixDataAccess dealerDiscountMatrixDataAccess = new DealerDiscountMatrixDataAccess();
            return dealerDiscountMatrixDataAccess;
        }
        public IDealerE1MarginDataAccess ResolverDealerE1MarginDataAccess()//ResolveDealerReplenishmentDataAccess
        {
            IDealerE1MarginDataAccess dealerE1MarginDataAccess = new DealerE1MarginDataAccess();
            return dealerE1MarginDataAccess;
        }

        public IDealerReplenishmentDataAccess ResolveDealerReplenishmentDataAccess()//ResolverCityMasterDataAccess
        {
            IDealerReplenishmentDataAccess dealerReplenishmentDataAccess = new DealerReplenishmentDataAccess();
            return dealerReplenishmentDataAccess;
        }

        public ICityMasterDataAccess ResolverCityMasterDataAccess()//ResolverInvoiceListDataAccess
        {
            ICityMasterDataAccess cityMasterDataAccess = new CityMasterDataAccess();
            return cityMasterDataAccess;
        }
        public IInvoiceListDataAccess ResolverInvoiceListDataAccess()//ResolverStockVarianceDataAccess
        {
            IInvoiceListDataAccess invoiceListDataAccess = new InvoiceListDataAccess();
            return invoiceListDataAccess;
        }

        public IStockVarianceDataAccess ResolverStockVarianceDataAccess()//ResolverGRListDataAccess
        {
            IStockVarianceDataAccess stockVarianceDataAccess = new StockVarianceDataAccess();
            return stockVarianceDataAccess;
        }


        public IGRListDataAccess ResolverGRListDataAccess()//ResolverGRListDataAccess
        {
            IGRListDataAccess grListDataAccess = new GRListDataAccess();
            return grListDataAccess;
        }

        public IBillingListDataAccess ResolverBillingListDataAccess()
        {
            IBillingListDataAccess billingListDataAccess = new BillingListDataAccess();
            return billingListDataAccess;
        }

        public IDebitNoteMasterDataAccess ResolverDebitNoteMasterDataAccess()
        {
            IDebitNoteMasterDataAccess debitNoteMasterDataAccess = new DebitNoteMasterDataAccess();
            return debitNoteMasterDataAccess;
        }

        public IStockMovementReportDataAccess ResolverStockMovementReportDataAccess()//ResolveuploadSODataAccessDataAccess()
        {
            IStockMovementReportDataAccess stockMovementDataAccess = new StockMovementReportDataAccess();
            return stockMovementDataAccess;
        }

        public IUploadSODataAccess ResolveuploadSODataAccessDataAccess()//ResolveuploadSODataAccessDataAccess()
        {
            IUploadSODataAccess uoploadsodataaccess = new UploadSODataAccess();
            return uoploadsodataaccess;
        }
    }
}
