using BusinessComponent;
using CEMS.BusinessComponent;
using CEMS.IBusinessComponent;
using IBusinessComponent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.BusinessComponent.Resolver
{
    public class Resolver
    {
        public IPOReplinishmentBusinessComponent ResolvePOReplinshmentBusinessComponent()
        {
            IPOReplinishmentBusinessComponent pOReplinshmentBusinessComponent = new POReplinishmentBusinessComponent();
            return pOReplinshmentBusinessComponent;
        }
        public ILoginBusinessComponent ResolveLogInBusinessComponent()
        {
            ILoginBusinessComponent businessComponent = new LoginBusinessComponent();
            return businessComponent;
        }


        public ISalesOrderCreationBusinessComponent ResolveSalesOrderCreationBusinessComponent()
        {
            ISalesOrderCreationBusinessComponent businessComponent = new SalesOrderCreationBusinessComponent();
            return businessComponent;
        }
        public IIncoTermsBusinessComponent ResolveIncoTermsBusinessComponent()
        {
            IIncoTermsBusinessComponent incoturmBussinessComponent = new IncoTermsBusinessComponent();
            return incoturmBussinessComponent;
        }

        public IPurchaseOrderBusinessComponent ResolvePurchaseOrderBusinessComponent()
        {
            IPurchaseOrderBusinessComponent purchaseOrderBussinessComponent = new PurchaseOrderBusinessComponent();
            return purchaseOrderBussinessComponent;
        }

        //public IPaymentTermsBusinessComponent ResolvePaymentTermsBusinessComponent()
        //{
        //    IPaymentTermsBusinessComponent ipaymentTermsBusinessComponent = new PaymentTermsBusinessComponent();
        //    return ipaymentTermsBusinessComponent;
        //}


        //public IBuildMasterBusinessComponent ResolveBuildMasterBusinessComponent()
        //{
        //    IBuildMasterBusinessComponent buildMasterBusinessComponent = new BuildMasterBusinessComponent();
        //    return buildMasterBusinessComponent;
        //}


        public IRoleMasterBusinessComponent ResolveRoleMasterBusinessComponent()
        {
            IRoleMasterBusinessComponent iRolemasterBussinessComponent = new RoleMasterBusinessComponent();
            return iRolemasterBussinessComponent;
        }

        public IWareHouseMasterBusinessComponent ResolveWareHouseMasterBusinessComponent()
        {
            IWareHouseMasterBusinessComponent iwarehouseBussinessComponent = new WareHouseMasterBusinessComponent();
            return iwarehouseBussinessComponent;
        }

        public ICreateDeliveryBussinessComponent ResolveCreateDeliveryBusinessComponent()
        {
            ICreateDeliveryBussinessComponent icreatedeliverybussinessCompnent = new CreateDeliveryBussinesComponent();
            return icreatedeliverybussinessCompnent;
        }


        public IGoodsIssueBussinessComponent ResolveGoodsIssueBussinessCOmponent()
        {
            IGoodsIssueBussinessComponent igoodsissueBussinessComponent = new GoodsIssueBussinessComponent();
            return igoodsissueBussinessComponent;
        }

        public ISalesOrderBillingBussinessComponent ResolveSalesOrderBillingComponent()
        {
            ISalesOrderBillingBussinessComponent isalesOrderBillingBussinessComponent = new SalesOrderBillingBussinessComponent();
            return isalesOrderBillingBussinessComponent;
        }


        public IWareHouseMasterBusinessComponent resolverWareHouseMasterBusinessComponent()
        {
            IWareHouseMasterBusinessComponent wareHouseMasterBusinessComponent = new WareHouseMasterBusinessComponent();
            return wareHouseMasterBusinessComponent;
        }

        public IRoleMasterBusinessComponent resolveRoleMasterBusinessComponent()
        {
            IRoleMasterBusinessComponent roleMasterBusinessComponent = new RoleMasterBusinessComponent();
            return roleMasterBusinessComponent;
        }

        public ITaxTypeMasterBusinessComponent ResolveTaxTypeMasterBusinessComponent()
        {
            ITaxTypeMasterBusinessComponent taxTypeMasterBusinessComponent = new TaxTypeMasterBusinessComponent();
            return taxTypeMasterBusinessComponent;
        }

        public ICustomerMasterBusinessComponent ResolveCustomerMasterBusinessComponent()
        {
            ICustomerMasterBusinessComponent ipaymentTermsBusinessComponent = new CustomerMasterBusinessComponent();
            return ipaymentTermsBusinessComponent;
        }

        public IRegionMasterBusinessComponent ResolveRegionMasterBusinessComponent()
        {
            IRegionMasterBusinessComponent regionMasterBusinessComponent = new RegionMasterBusinessComponent();
            return regionMasterBusinessComponent;
        }

        public IDealerMaster2BusinessComponent ResolverDealerMaster2BusinessComponent()
        {
            IDealerMaster2BusinessComponent idealermaster2BusinessComponent = new DealerMaster2BusinessComponent();
            return idealermaster2BusinessComponent;
        }

        public IExpenseApproveRejectBusinessComponent ResolveExpenseApproveRejectBusinessComponent()
        {
            IExpenseApproveRejectBusinessComponent iexpenceAproverejectBusinessComponent = new ExpenseApproveRejectBusinessComponent();
            return iexpenceAproverejectBusinessComponent;
        }

        public IAdvanceRequestBusinessComponent ResolveAdvanceRequestBusinessComponent()
        {
            IAdvanceRequestBusinessComponent advanceRequestBusinessComponent = new AdvanceRequestBusinessComponent();
            return advanceRequestBusinessComponent;
        }

        public IAdvanseRequestApproveRejectBusinessComponent ResolveAdvanseRequestApproveRejectBusinessComponent()
        {
            IAdvanseRequestApproveRejectBusinessComponent advanseRequestApproveRejectBusinessComponent = new AdvanseRequestApproveRejectBusinessComponent();
            return advanseRequestApproveRejectBusinessComponent;
        }

        public IAdavaceRequestPaymentStatusBusinessComponent ResolveAdavaceRequestPaymentStatusBusinessComponent()
        {
            IAdavaceRequestPaymentStatusBusinessComponent adavaceRequestPaymentStatusBusinessComponent = new AdavaceRequestPaymentStatusBusinessComponent();
            return adavaceRequestPaymentStatusBusinessComponent;
        }

        public IMyLeaveRequestBusinessComponent ResolveMyLeaveRequestBusinessComponent()
        {
            IMyLeaveRequestBusinessComponent myLeaveRequestBusinessComponent = new MyLeaveRequestBusinessComponent();
            return myLeaveRequestBusinessComponent;
        }

        public IMyExpenseBusinessComponent ResolveMyExpenseBusinessComponent()
        {
            IMyExpenseBusinessComponent myExpenseBusinessComponent = new MyExpenseBusinessComponent();
            return myExpenseBusinessComponent;
        }

        public ILeave_ApplicationBusinessComponent ResolveLeave_ApplicationBusinessComponent()
        {
            ILeave_ApplicationBusinessComponent leave_ApplicationBusinessComponent = new Leave_ApplicationBusinessComponent();
            return leave_ApplicationBusinessComponent;
        }

        public IAssignLeaveBusinessComponent ReolveAssignLeaveBusinessComponent()
        {
            IAssignLeaveBusinessComponent assignLeaveBusinessComponent = new AssignLeaveBusinessComponent();
            return assignLeaveBusinessComponent;
        }


        //////13/12

        public ILeaveBalanceBusinessComponent ReolveLeaveBalanceBusinessComponent()
        {
            ILeaveBalanceBusinessComponent leaveBalanceBusinessComponent = new LeaveBalanceBusinessComponent();
            return leaveBalanceBusinessComponent;
        }

        public IAdminLeaveBusinessComponent ResolverAdminLeaveBusinessComponent()
        {
            IAdminLeaveBusinessComponent adminLeaveBusinessComponent = new AdminLeaveBusinessComponent();
            return adminLeaveBusinessComponent;
        }

        public IAdminAddHolidayBusinessComponent ResolverAdminAddHolidayBusinessComponent()
        {
            IAdminAddHolidayBusinessComponent adminAddHolidayBusinessComponent = new AdminAddHolidayBusinessComponent();
            return adminAddHolidayBusinessComponent;
        }

        public ILeave_ApprovalBusinessComponent ResolverLeave_ApprovalBusinessComponent()
        {
            ILeave_ApprovalBusinessComponent leave_ApprovalBusinessComponent = new Leave_ApprovalBusinessComponent();
            return leave_ApprovalBusinessComponent;
        }

        public IProductMasterBusinessComponent ResolverProductMasterBusinessComponent()
        {
            IProductMasterBusinessComponent preseneter = new ProductMasterBusinessComponent();
            return preseneter;
        }

        ///////////////////// Sakshi's Resolver

        public IPaymentTermsBusinessComponent ResolvePaymentTermsBusinessComponent()
        {
            IPaymentTermsBusinessComponent ipaymentTermsBusinessComponent = new PaymentTermsBusinessComponent();
            return ipaymentTermsBusinessComponent;
        }


        //public IBuildMasterBusinessComponent ResolveBuildMasterBusinessComponent()
        //{
        //    IBuildMasterBusinessComponent buildMasterBusinessComponent = new BuildMasterBusinessComponent();
        //    return buildMasterBusinessComponent;
        //}

        public IRoleMasterBusinessComponent ResolverRoleMasterBusinessComponent()
        {
            IRoleMasterBusinessComponent preseneter = new RoleMasterBusinessComponent();
            return preseneter;
        }

        public ITaxTypeMasterBusinessComponent ResolverTaxTypeMasterBusinessComponent()
        {
            ITaxTypeMasterBusinessComponent preseneter = new TaxTypeMasterBusinessComponent();
            return preseneter;
        }

        public IWareHouseMasterBusinessComponent ResolverWareHouseMasterBusinessComponent()
        {
            IWareHouseMasterBusinessComponent preseneter = new WareHouseMasterBusinessComponent();
            return preseneter;
        }

        public IUOMMasterBusinessComponent ResolverUOMMasterBusinessComponent()
        {
            IUOMMasterBusinessComponent preseneter = new UOMMasterBusinessComponent();
            return preseneter;
        }

        public ICreditNoteBusinessComponent ResolverCreditNoteBusinessComponent()
        {
            ICreditNoteBusinessComponent preseneter = new CreditNoteBuisinessComponent();
            return preseneter;
        }

        public IDebitNoteBusinessComponent ResolverDebitNoteBusinessComponent()
        {
            IDebitNoteBusinessComponent preseneter = new DebitNoteBusinessComponent();
            return preseneter;
        }

        public IStockListingBusinessComponent ResolverStockListingBusinessComponent()
        {
            IStockListingBusinessComponent preseneter = new StockListingBusinessComponent();
            return preseneter;
        }

        public IStockDisplayBusinessComponent ResolverStockDisplayBusinessComponent()
        {
            IStockDisplayBusinessComponent preseneter = new StockDisplayBusinessComponent();
            return preseneter;
        }

        public IStockDispositionRequestBusinessComponent ResolverStockDispositionRequestBusinessComponent()
        {
            IStockDispositionRequestBusinessComponent preseneter = new StockDispositionRequestBusinessComponent();
            return preseneter;
        }

        public IPhysicalInventoryBusinessComponent ResolverPhysicalInventoryBusinessComponent()
        {
            IPhysicalInventoryBusinessComponent preseneter = new PhysicalInventoryBusinessComponent();
            return preseneter;
        }

        public IPhysicalInventoryCountBusinessComponent ResolverPhysicalInventoryCountBusinessComponent()
        {
            IPhysicalInventoryCountBusinessComponent preseneter = new PhysicalInventoryCountBusinessComponent();
            return preseneter;
        }

        public IPhysicalInventoryApprovalBusinessComponent ResolverPhysicalInventoryApprovalBusinessComponent()
        {
            IPhysicalInventoryApprovalBusinessComponent preseneter = new PhysicalInventoryApprovalBusinessComponent();
            return preseneter;
        }

        public ICreateExpenseReportBusinessComponent ResolverCreateExpenseReportBusinessComponent()
        {
            ICreateExpenseReportBusinessComponent createExpenseReportBusinessComponent = new CreateExpenseReportBusinessComponent();
            return createExpenseReportBusinessComponent;
        }

        public IExpMgmntAdminBusinessComponent ResolverExpMgmntAdminBusinessComponent()
        {
            IExpMgmntAdminBusinessComponent expMgmntAdminBusinessComponent = new ExpMgmntAdminBusinessComponent();
            return expMgmntAdminBusinessComponent;
        }

        public ISampleRequestBusinessComponent ResolverSampleRequestBusinessComponent()
        {
            ISampleRequestBusinessComponent sampleRequestBusinessComponent = new SampleRequestBusinessComponent();
            return sampleRequestBusinessComponent;
        }

        public IAccessModuleMasterBusinessComponent ResolverAccessModuleMasterBusinessComponent()
        {
            IAccessModuleMasterBusinessComponent accessModuleMasterBusinessComponent = new AccessModuleMasterBusinessComponent();
            return accessModuleMasterBusinessComponent;
        }

        public IGoodsReceiptReversalBusinessComponent ResolverGoodsReceiptReversalBusinessComponent()
        {
            IGoodsReceiptReversalBusinessComponent goodsReceiptReversalBusinessComponent = new GoodsReceiptReversalBusinessComponent();
            return goodsReceiptReversalBusinessComponent;
        }

        public IGoodsIssueReversalBusinessComponent ResolverGoodsIssueReversalBusinessComponent()
        {
            IGoodsIssueReversalBusinessComponent goodsIssueReversalBusinessComponent = new GoodsIssueReversalBusinessComponent();
            return goodsIssueReversalBusinessComponent;
        }

        public ISOPaymentBusinessComponent ResolverSOPaymentBusinessComponent()
        {
            ISOPaymentBusinessComponent sOPaymentBusinessComponent = new SOPaymentBusinessComponent();
            return sOPaymentBusinessComponent;
        }

        public IGoodsReceiptBusinessComponent ResolverGoodsReceiptBusinessComponent()
        {
            IGoodsReceiptBusinessComponent goodsReceiptBusinessComponent = new GoodsReceiptBusinessComponent();
            return goodsReceiptBusinessComponent;
        }

        public IMRPBusinessComponent ResolverMRPBusinessComponent()
        {
            IMRPBusinessComponent MRP_BusinessComponent = new MRPBusinessComponent();
            return MRP_BusinessComponent;
        }

        public ICSTBusinessComponent ResolverCSTBusinessComponent()
        {
            ICSTBusinessComponent cstBusinessComponent = new CSTBusinessComponent();
            return cstBusinessComponent;
        }

        public IBasicPriceBusinessComponent ResolverBasicPriceBusinessComponent()
        {
            IBasicPriceBusinessComponent basicPriceBusinessComponent = new BasicPriceBusinessComponent();
            return basicPriceBusinessComponent;
        }

        public IFreightBusinessComponent ResolverFreightBusinessComponent()
        {
            IFreightBusinessComponent freightBusinessComponent = new FreightBusinessComponent();
            return freightBusinessComponent;
        }

        public IOtherTaxesBusinessComponent ResolverOtherTaxesBusinessComponent()
        {
            IOtherTaxesBusinessComponent otherTaxesBusinessComponent = new OtherTaxesBusinessComponent();
            return otherTaxesBusinessComponent;
        }

        public IDealerMarginMasterBusinessComponent ResolverDealerMarginMasterBusinessComponent()
        {
            IDealerMarginMasterBusinessComponent dealerMarginMasterBusinessComponent = new DealerMarginMasterBusinessComponent();
            return dealerMarginMasterBusinessComponent;
        }

        public ILocalVatBusinessComponent ResolverLocalVatBusinessComponent()
        {
            ILocalVatBusinessComponent localVatBusinessComponent = new LocalVatBusinessComponent();
            return localVatBusinessComponent;
        }

        public IUserMasterBusinessComponent ResolveUserMasterBusinessComponent()
        {
            IUserMasterBusinessComponent userMasterBusinessComponent = new UserMasterBusinessComponent();
            return userMasterBusinessComponent;
        }
        public INumberRangeBusinessComponent ResolverNumberRangeBusinessComponent()
        {
            INumberRangeBusinessComponent numberRangeBusinessComponent = new NumberRangeBusinessComponent();
            return numberRangeBusinessComponent;
        }
        public IReasonMasterBusinessComponent ResolverReasonMasterBusinessComponent()
        {
            IReasonMasterBusinessComponent reasonMasterBusinessComponent = new ReasonMasterBusinessComponent();
            return reasonMasterBusinessComponent;
        }

        public IGoodsReceiptBusinessComponent ResolveGoodsReceiptBusinessComponent()
        {
            IGoodsReceiptBusinessComponent goodsReceiptBusinessComponent = new GoodsReceiptBusinessComponent();
            return goodsReceiptBusinessComponent;
        }

        public IStateMasterBusinessComponent ResolverStateMasterBusinessComponent()
        {
            IStateMasterBusinessComponent stateMasterBusinessComponent = new StateMasterBusinessComponent();
            return stateMasterBusinessComponent;
        }


        public IPurchaseOrderListBusinessComponent ResolverPurchaseOrderListBusinessComponent()
        {
            IPurchaseOrderListBusinessComponent reasonMasterBusinessComponent = new PurchaseOrderListBusinessComponent();
            return reasonMasterBusinessComponent;
        }



        public IStockDispositionApproveBusinessComponent ResolveStockDispositionApproveBusinessComponent()
        {
            IStockDispositionApproveBusinessComponent stockdispositionApproveBusinessComponent = new StockDespositionApproveBusinessComponent();
            return stockdispositionApproveBusinessComponent;
        }

        public ISampleApprovalBusinessComponent ResolveISampleApprovalBusinessComponent()
        {
            ISampleApprovalBusinessComponent sampleApprovalBusinessComponent = new SampleApprovalBusinessComponent();
            return sampleApprovalBusinessComponent;
        }
        public IStockMovementBusinessComponent ResolveIStockMovementBusinessComponent()
        {
            IStockMovementBusinessComponent stockMovementBusinessComponent = new StockMovementBusinessComponent();
            return stockMovementBusinessComponent;
        }
        public IPOPaymentBusinessComponent ResolverPOPaymentBusinessComponent()
        {
            IPOPaymentBusinessComponent poPaymentBusinessComponent = new POPaymentBusinessComponent();
            return poPaymentBusinessComponent;
        }

       
        public IUOMConversionBusinessComponent ResolverUOMConversionBusinessComponent()
        {
            IUOMConversionBusinessComponent uomConversionBusinessComponent = new UOMConversionBusinessComponent();
            return uomConversionBusinessComponent;
        }

        public ICRCCUSTGROUPBusinessComponent ResolverCRCCUSTGROUPBusinessComponent()
        {
            ICRCCUSTGROUPBusinessComponent cRCCUSTGROUPBusinessComponent = new CRCCUSTGROUPBusinessComponent();
            return cRCCUSTGROUPBusinessComponent;
        }

        public ISEGMENTBusinessComponent ResolverSEGMENTBusinessComponent()
        {
            ISEGMENTBusinessComponent sEGMENTBusinessComponent = new SEGMENTBusinessComponent();
            return sEGMENTBusinessComponent;
        }

        public ISEGMENT2BusinessComponent ResolverSEGMENT2BusinessComponent()
        {
            ISEGMENT2BusinessComponent sEGMENT2BusinessComponent = new SEGMENT2BusinessComponent();
            return sEGMENT2BusinessComponent;
        }
        //ResolverTransportTypeBusinessComponent

        public IDesignationDataBusinessComponent ResolverDesignationDataBusinessComponent()
        {
            IDesignationDataBusinessComponent designationBussinessComponent = new DesignationDataBusinessComponent();
            return designationBussinessComponent;
        }

        public IMonthlyEntitlementsBusinessComponent ResolverMonthlyEntitlementsBusinessComponent()
        {
            IMonthlyEntitlementsBusinessComponent monthlyEntilementBussinessComponent = new MonthlyEntitlementsBusinessComponent();
            return monthlyEntilementBussinessComponent;
        }

        public ITransportTypeBusinessComponent ResolverTransportTypeBusinessComponent()
        {
            ITransportTypeBusinessComponent transportTypeBusinessComponent = new TransportTypeBusinessComponent();
            return transportTypeBusinessComponent;
        }

        public ICustomerTypeBusinessComponent ResolverCustomerTypeBusinessComponent()
        {
            ICustomerTypeBusinessComponent customerTypeBusinessComponent = new CustomerTypeBusinessComponent();
            return customerTypeBusinessComponent;
        }
        public IDiscountMatrixMasterBusinessComponent ResolverDiscountMatrixMasterBusinessComponent()
        {
            IDiscountMatrixMasterBusinessComponent discountMatrixMasterBusinessComponent = new DiscountMatrixMasterBusinessComponent();
            return discountMatrixMasterBusinessComponent;
        }

        public IPriceGroupBusinessComponent ResolverPriceGroupBusinessComponent()
        {
            IPriceGroupBusinessComponent discountMatrixMasterBusinessComponent = new PriceGroupBusinessComponent();
            return discountMatrixMasterBusinessComponent;
        }
        public IIndustryTypeBusinessComponent ResolverIndustryTypeBusinessComponent()
        {
            IIndustryTypeBusinessComponent industryTypeBusinessComponent = new IndustryTypeBusinessComponent();
            return industryTypeBusinessComponent;
        }
        public ICustomerGroupBusinessComponent ResolverCustomerGroupBusinessComponent()
        {
            ICustomerGroupBusinessComponent customerGroupBusinessComponent = new CustomerGroupBusinessComponent();
            return customerGroupBusinessComponent;
        }

        public ICityTypeBusinessComponent ResolveCityTypeBusinessComponent()
        {
            ICityTypeBusinessComponent cityTypeBusinessComponent = new CityTypeBusinessComponent();
            return cityTypeBusinessComponent;
        }


        public ILodingTypeBusinessComponent ResolveLodingTypeBusinessComponent()
        {
            ILodingTypeBusinessComponent lodingTypeBusinessComponent = new LodingTypeBusinessComponent();
            return lodingTypeBusinessComponent;
        }

        public ILodgingLimitsBusinessComponent ResolverLodgingLimitsBusinessComponent()
        {
            ILodgingLimitsBusinessComponent lodgingLimitsBusinessComponent = new LodgingLimitsBusinessComponent();
            return lodgingLimitsBusinessComponent;
        }

        public IFoodLimitsBusinessComponent ResolverFoodLimitsBusinessComponent()
        {
            IFoodLimitsBusinessComponent foodLimitsBusinessComponent = new FoodLimitsBusinessComponent();
            return foodLimitsBusinessComponent;
        }
        public IModeofTransportBusinessComponent ResolverModeofTransportBusinessComponent()
        {
            IModeofTransportBusinessComponent modeofTransportBusinessComponent = new ModeofTransportBusinessComponent();
            return modeofTransportBusinessComponent;
        }
        public ITourTypeBusinessComponent ResolverTourTypeBusinessComponent()
        {
            ITourTypeBusinessComponent tourTypeBusinessComponent = new TourTypeBusinessComponent();
            return tourTypeBusinessComponent;
        }
        public IMonthlyEntitleMentLimitsBusinessComponent ResolverMonthlyEntitleMentLimitsBusinessComponent()
        {
            IMonthlyEntitleMentLimitsBusinessComponent monthlyEntitleMentLimitsBusinessComponent = new MonthlyEntitleMentLimitsBusinessComponent();
            return monthlyEntitleMentLimitsBusinessComponent;
        }
       
        public ITourLimitsBusinessComponent ResolverTourLimitsBusinessComponent()
        {
            ITourLimitsBusinessComponent tourLimitsBusinessComponent = new TourLimitsBusinessComponent();
            return tourLimitsBusinessComponent;
        }
        public IFunctionalTeamBusinessComponent ResolverFunctionalTeamBusinessComponent()
        {
            IFunctionalTeamBusinessComponent functionalTeamBusinessComponent = new FunctionalTeamBusinessComponent();
            return functionalTeamBusinessComponent;
        }
        public ICompOffBusinessComponent ResolverCompOffBusinessComponent()
        {
            ICompOffBusinessComponent compOffBusinessComponent = new CompOffBusinessComponent();
            return compOffBusinessComponent;
        }
        public IDealerPOPaymentBusinessComponent ResolverDealerPOPaymentBusinessComponent()
        {
            IDealerPOPaymentBusinessComponent dealerPOPaymentBusinessComponent = new DealerPOPaymentBusinessComponent();
            return dealerPOPaymentBusinessComponent;
        }

        public IClaimsBusinessComponent ResolverclaimsBusinessComponent()
        {
            IClaimsBusinessComponent claimsBusinessComponent = new ClaimsBusinessComponent();
            return claimsBusinessComponent;
        }



        public ICustomerReturnBusinessComponent ResolverCustomerReturnBusinessComponent()
        {
            ICustomerReturnBusinessComponent customerReturnBusinessComponent = new CustomerReturnBusinessComponent();
            return customerReturnBusinessComponent;
        }

        public IBasicSalesPriceBusinessComponent ResolverBasicSalesPriceBusinessComponent()
        {
            IBasicSalesPriceBusinessComponent basicSalesPriceBusinessComponent = new BasicSalesPriceBusinessComponent();
            return basicSalesPriceBusinessComponent;
        }
        public IDealerReplenishmentBusinessComponent ResolveDealerReplenishmentBusinessComponent()//ResolveDealerReplenishmentBusinessComponent
        {
            IDealerReplenishmentBusinessComponent dealerReplenishmentBusinessComponent = new DealerReplenishmentBusinessComponent();
            return dealerReplenishmentBusinessComponent;
        }
        public IDealerDiscountMatrixBusinessComponent ResolverDealerDiscountMatrixBusinessComponent()//ResolverDealerE1MarginBusinessComponent
        {
            IDealerDiscountMatrixBusinessComponent dealerDiscountMatrixBusinessComponent = new DealerDiscountMatrixBusinessComponent();
            return dealerDiscountMatrixBusinessComponent;
        }
        public IDealerE1MarginBusinessComponent ResolverDealerE1MarginBusinessComponent()//ResolveDealerReplenishmentBusinessComponent
        {
            IDealerE1MarginBusinessComponent dealerE1MarginBusinessComponent = new DealerE1MarginBusinessComponent();
            return dealerE1MarginBusinessComponent;
        }


        public ICityMasterBusinessComponent ResolverCityMasterBusinessComponent()//ResolverInvoiceListBusinessComponent
        {
            ICityMasterBusinessComponent cityMasterBusinessComponent = new CityMasterBusinessComponent();
            return cityMasterBusinessComponent;
        }
        public IInvoiceListBusinessComponent ResolverInvoiceListBusinessComponent()//ResolverStockVarianceBusinessComponent
        {
            IInvoiceListBusinessComponent invoiceListBusinessComponent = new InvoiceListBusinessComponent();
            return invoiceListBusinessComponent;
        }

        public IStockVarianceBusinessComponent ResolverStockVarianceBusinessComponent()//ResolverGRListBusinessComponent
        {
            IStockVarianceBusinessComponent stockVarianceBusinessComponent = new StockVarianceBusinessComponent();
            return stockVarianceBusinessComponent;
        }

        public IGRListBusinessComponent ResolverGRListBusinessComponent()//ResolverGRListBusinessComponent
        {
            IGRListBusinessComponent grListBusinessComponent = new GRListBusinessComponent();
            return grListBusinessComponent;
        }
        public IBillingListBusinessComponent ResolverBillingListBusinessComponent()
        {
            IBillingListBusinessComponent billingListBusinessComponent = new BillingListBusinessComponent();
            return billingListBusinessComponent;
        }

        public IDebitNoteMasterBusinessComponent ResolverDebitNoteMasterBusinessComponent()
        {
            IDebitNoteMasterBusinessComponent debitNoteMasterBusinessComponent = new DebitNoteMasterBusinessComponent();
            return debitNoteMasterBusinessComponent;
        }

        public IStockMovementReportBusinessComponent ResolverStockMovementReportBusinessComponent()//ResolveIUploadSOBusinessComponent
        {
            IStockMovementReportBusinessComponent stockMovementBusinessComponent = new StockMovementReportBusinessComponent();
            return stockMovementBusinessComponent;
        }

        public IUploadSOBusinessComponent ResolveIUploadSOBusinessComponent()//ResolveIUploadSOBusinessComponent
        {
            IUploadSOBusinessComponent uploadsoBusinessComponent = new UploadSOBusinessComponent();
            return uploadsoBusinessComponent;
        }
    }
}
