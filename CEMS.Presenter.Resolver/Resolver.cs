using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.Presenter.Resolver
{
    public class Resolver
    {

        public IPoReplenishmentPresenter ResolvePoReplinishment()
        {
            IPoReplenishmentPresenter PoReplinshmentPresenter = new POReplinishmentPresenter();
            return PoReplinshmentPresenter;
        }

        public ILoginPresenter ResolveLogInPresenter()
        {
            ILoginPresenter loginPresenter = new LoginPresenter();
            return loginPresenter;
        }

        public ISalesOrderCreationPresenter ResolveSalesOrderPresenter()
        {
            ISalesOrderCreationPresenter salesOrderPresenter = new SalesOrderCreationPresenter();
            return salesOrderPresenter;
        }

        public IIncoTermsPresenter ResolverIncoTermsPresenter()
        {
            IIncoTermsPresenter incoturmPresenter = new IncoTermsPresenter();
            return incoturmPresenter;
        }

        public IPurchaseOrder ResolverPurchaseOrderPresenter()
        {
            IPurchaseOrder purchaseOrder = new PurchaseOrder();
            return purchaseOrder;
        }

        public IPaymentTermsPresenter ResolverPaymentTermsPresenter()
        {
            IPaymentTermsPresenter preseneter = new PaymentTermsPresenter();
            return preseneter;
        }

        //public IBuildMasterPresenter ResolverBuildMasterPresenter()
        //{
        //    IBuildMasterPresenter preseneter = new BuildMasterPresenter();
        //    return preseneter;
        //}

        public IRoleMasterPresenter ResolverRoleMasterPresenter()
        {
            IRoleMasterPresenter irolemasterPresenter = new RoleMasterPresenter();
            return irolemasterPresenter;

        }

        public IWareHouseMasterPresenter ResolverWareHouseMasterPresenter()
        {
            IWareHouseMasterPresenter iwarehousepresenter = new WareHouseMasterPresenter();
            return iwarehousepresenter;

        }

        public ICreateDeliveryPresenter ResolveCreateDeliveryPresenter()
        {
            ICreateDeliveryPresenter icreatedelivery = new CreateDeliveryPresenter();
            return icreatedelivery;
        }

        public IGoodIssuePresenter ResolveGoodsIssuePresenter()
        {
            IGoodIssuePresenter igoodissuePresenter = new GoodsIssuePresenter();
            return igoodissuePresenter;
        }

        public ISalesOrderBillingPresenter ResolveSalesOrderBillingPresenter()
        {
            ISalesOrderBillingPresenter isalesorderbillingPresenter = new SalesOrderBillingPresenter();
            return isalesorderbillingPresenter;
        }

        public ITaxTypeMasterPresenter ResolverTaxTypeMasterPresenter()
        {
            ITaxTypeMasterPresenter PresrntertaxTypeMasterPresenter = new TaxTypeMasterPresenter();
            return PresrntertaxTypeMasterPresenter;
        }

        public ICustomerMasterPresenter ResolverCustomerMasterPresenter()
        {
            ICustomerMasterPresenter preseneter = new CustomerMasterPresenter();
            return preseneter;
        }

        public IRegionMasterPresenter ResolverRegionMasterPresenter()
        {
            IRegionMasterPresenter PresenterregionMasterPresenter = new RegionMasterPresenter();
            return PresenterregionMasterPresenter;
        }

        public IDealerMaster2Presenter ResolverDealerMaster2Presenter()
        {
            IDealerMaster2Presenter idealermaster2dataaccess = new DealerMaster2Presenter();
            return idealermaster2dataaccess;
        }

        public IExpenseApproveRejectPresenter ResolveExpenseApproveRejectPresenter()
        {
            IExpenseApproveRejectPresenter iexpenceAproverejectPresenter = new ExpenseApproveRejectPresenter();
            return iexpenceAproverejectPresenter;
        }

        public IAdvanceRequestPresenter ResolverAdvanceRequestPresenter()
        {
            IAdvanceRequestPresenter advanceRequestPresenter = new AdvanceRequestPresenter();
            return advanceRequestPresenter;
        }

        public IAdvanseRequestApproveRejectPresenter ResolverAdvanseRequestApproveRejectPresenter()
        {
            IAdvanseRequestApproveRejectPresenter advanseRequestApproveRejectPresenter = new AdvanseRequestApproveRejectPresenter();
            return advanseRequestApproveRejectPresenter;
        }

        public IAdavaceRequestPaymentStatusPresenter ResolverAdavaceRequestPaymentStatusPresenter()
        {
            IAdavaceRequestPaymentStatusPresenter adavaceRequestPaymentStatusPresenter = new AdavaceRequestPaymentStatusPresenter();
            return adavaceRequestPaymentStatusPresenter;
        }

        public IMyLeaveRequestPresenter ResolverMyLeaveRequestPresenter()
        {
            IMyLeaveRequestPresenter myLeaveRequestPresenter = new MyLeaveRequestPresenter();
            return myLeaveRequestPresenter;
        }

        public IMyExpensePresenter ResolveMyExpensePresenter()
        {
            IMyExpensePresenter myExpencePresenter = new MyExpensePresenter();
            return myExpencePresenter;
        }

        public ILeave_ApplicationPresenter ResolverLeave_ApplicationPresenter()
        {
            ILeave_ApplicationPresenter leave_ApplicationPresenter = new Leave_ApplicationPresenter();
            return leave_ApplicationPresenter;
        }

        public IAssignLeavePresenter ResolverAssignLeavePresenter()
        {
            IAssignLeavePresenter AssignLeavePresenter = new AssignLeavePresenter();
            return AssignLeavePresenter;
        }


        ////////////// ResolverExpMgmntAdminPresenter


        public IExpMgmntAdminPresenter ResolverExpMgmntAdminPresenter()
        {
            IExpMgmntAdminPresenter expmgmtAdminPresenter = new ExpMgmntAdminPresenter();
            return expmgmtAdminPresenter;

        }

        public ILeaveBalancePresenter ResolverLeaveBalancePresenter()
        {
            ILeaveBalancePresenter leaveBalancePresenter = new LeaveBalancePresenter();
            return leaveBalancePresenter;
        }

        public IAdminLeavePresenter ResolverAdminLeavePresenter()
        {
            IAdminLeavePresenter adminLeavePresenter = new AdminLeavePresenter();
            return adminLeavePresenter;
        }

        public IAdminAddHolidayPresenter ResolverAdminAddHolidayPresenter()
        {
            IAdminAddHolidayPresenter adminAddHolidayPresenter = new AdminAddHolidayPresenter();
            return adminAddHolidayPresenter;
        }

        public ILeave_ApprovalPresenter ResolverILeave_ApprovalPresenter()
        {
            ILeave_ApprovalPresenter iLeave_ApprovalPresenter = new Leave_ApprovalPresenter();
            return iLeave_ApprovalPresenter;
        }

        public IProductMasterPresenter ResolverProductMasterPresenter()
        {
            IProductMasterPresenter preseneter = new ProductMasterPresenter();
            return preseneter;
        }

        public ICreateExpenseReportPresenter ResolverCreateExpenseReportPresenter()
        {
            ICreateExpenseReportPresenter createExpenceReportPresenter = new CreateExpenseReportPresenter();
            return createExpenceReportPresenter;
        }

        /// <summary>

        /// </summary>
        /// <returns></returns>


        public IUOMMasterPresenter ResolverUOMMasterPresenter()
        {
            IUOMMasterPresenter preseneter = new UOMMasterPresenter();
            return preseneter;
        }

        public ICreditNotePresenter ResolverCreditNotePresenter()
        {
            ICreditNotePresenter preseneter = new CreditNotePresenter();
            return preseneter;
        }

        public IDebitNotePresenter ResolverDebitNotePresenter()
        {
            IDebitNotePresenter preseneter = new DebitNotePresenter();
            return preseneter;
        }

        public IStockListingPresenter ResolverStockListingPresenter()
        {
            IStockListingPresenter preseneter = new StockListingPresenter();
            return preseneter;
        }

        public IStockDisplayPresenter ResolverStockDisplayPresenter()
        {
            IStockDisplayPresenter preseneter = new StockDisplayPresenter();
            return preseneter;
        }

        public IStockDispositionRequestPresenter ResolverStockDispositionRequestPresenter()
        {
            IStockDispositionRequestPresenter preseneter = new StockDispositionRequestPresenter();
            return preseneter;
        }

        public IPhysicalInventoryPresenter ResolverPhysicalInventoryPresenter()
        {
            IPhysicalInventoryPresenter preseneter = new PhysicalInventoryPresenter();
            return preseneter;
        }

        public IPhysicalInventoryCountPresenter ResolverPhysicalInventoryCountPresenter()
        {
            IPhysicalInventoryCountPresenter preseneter = new PhysicalInventoryCountPresenter();
            return preseneter;
        }

        public IPhysicalInventoryApprovalPresenter ResolverPhysicalInventoryApprovalPresenter()
        {
            IPhysicalInventoryApprovalPresenter preseneter = new PhysicalInventoryApprovalPresenter();
            return preseneter;
        }

        public ISampleRequestPresenter ResolverSampleRequestPresenter()
        {
            ISampleRequestPresenter SampleRequestpreseneter = new SampleRequestPresenter();
            return SampleRequestpreseneter;
        }

        public IAccessModuleMasterPresenter ResolverAccessModuleMasterPresenter()
        {
            IAccessModuleMasterPresenter AccessModuleMasterpreseneter = new AccessModuleMasterPresenter();
            return AccessModuleMasterpreseneter;
        }

        public IGoodsReceiptReversalPresenter ResolverGoodsReceiptReversalPresenter()
        {
            IGoodsReceiptReversalPresenter goodsReceiptReversalPresenter = new GoodsReceiptReversalPresenter();
            return goodsReceiptReversalPresenter;
        }

        public ISOPaymentPresenter ResolverSOPaymentPresenter()
        {
            ISOPaymentPresenter goodssoPaymentPresenter = new SOPaymentPresenter();
            return goodssoPaymentPresenter;
        }

        public IGoodsIssueReversalPresenter ResolverGoodsIssueReversalPresenter()
        {
            IGoodsIssueReversalPresenter goodsIssueReversalPresenter = new GoodsIssueReversalPresenter();
            return goodsIssueReversalPresenter;
        }

        public IGoodsReceiptPresenter ResolverGoodsReceiptPresenter()
        {
            IGoodsReceiptPresenter goodsReceiptPresenter = new GoodsReceiptPresenter();
            return goodsReceiptPresenter;
        }

        public IMRPPresenter ResolverMRPPresenter()
        {
            IMRPPresenter mrpPresenter = new MRPPresenter();
            return mrpPresenter;
        }

        public ICSTPresenter ResolverCSTPresenter()
        {
            ICSTPresenter ctcPresenter = new CSTPresenter();
            return ctcPresenter;
        }

        public IBasicPricePresenter ResolverBasicPricePresenter()
        {
            IBasicPricePresenter basicPricePresenter = new BasicPricePresenter();
            return basicPricePresenter;
        }

        public IFreightPresenter ResolverFreightPresenter()
        {
            IFreightPresenter freightPresenter = new FreightPresenter();
            return freightPresenter;
        }

        public IOtherTaxesPresenter ResolverOtherTaxesPresenter()
        {
            IOtherTaxesPresenter otherTaxesPresenter = new OtherTaxesPresenter();
            return otherTaxesPresenter;
        }

        public IDealerMarginMasterPresenter ResolverDealerMarginMasterPresenter()
        {
            IDealerMarginMasterPresenter dealerMarginMasterPresenter = new DealerMarginMasterPresenter();
            return dealerMarginMasterPresenter;
        }

        public ILocalVatPresenter ResolverLocalVatPresenter()
        {
            ILocalVatPresenter localVatPresenter = new LocalVatPresenter();
            return localVatPresenter;
        }

        public IUserMasterPresenter ResolveUserMasterPresenter()
        {
            IUserMasterPresenter userMasterPresenter = new UserMasterPresenter();
            return userMasterPresenter;
        }

        public INumberRangePresenter ResolverNumberRangePresenter()
        {
            INumberRangePresenter numberRangePresenter = new NumberRangePresenter();
            return numberRangePresenter;
        }

        public IReasonMasterPresenter ResolverReasonMasterPresenter()
        {
            IReasonMasterPresenter reasonmasterpresenter = new ReasonMasterPresenter();
            return reasonmasterpresenter;

        }

        public IGoodsReceiptPresenter ResolveGoodsReceiptPresenter()
        {
            IGoodsReceiptPresenter goodsReceiptPresenter = new GoodsReceiptPresenter();
            return goodsReceiptPresenter;
        }
        public IStateMasterPresenter ResolverStateMasterPresenter()
        {
            IStateMasterPresenter stateMasterPresenter = new StateMasterPresenter();
            return stateMasterPresenter;
        }

        public IPurchaseOrderListPresenter ResolverPurchaseOrderListPresenter()
        {
            IPurchaseOrderListPresenter purchaseOrderListPresenter = new PurchaseOrderListPresenter();
            return purchaseOrderListPresenter;
        }
       
        public ISampleApprovalPresenter ResolverSampleApprovalPresenter()
        {
            ISampleApprovalPresenter sampleApprovalPresenter = new SampleApprovalPresenter();
            return sampleApprovalPresenter;
        }
        public IStockMovementPresenter ResolverstockMovementPresenter()
        {
            IStockMovementPresenter stockMovementPresenter = new StockMovementPresenter();
            return stockMovementPresenter;
        }

        public IStockDespositionApprovePresenter ResolverStockDespositionApprovePresenter()
        {
            IStockDespositionApprovePresenter stockdispositionApprovePresenter = new StockDespositionApprovePresenter();
            return stockdispositionApprovePresenter;
        }

        public IPOPaymentPresenter ResolverPOPaymentPresenter()
        {
            IPOPaymentPresenter poPaymentPresenter = new POPaymentPresenter();
            return poPaymentPresenter;
        }

        
        public IUOMConversionPresenter ResolverUOMConversionPresenter()
        {
            IUOMConversionPresenter uomConversionDataAccess = new UOMConversionPresenter();
            return uomConversionDataAccess;
        }

        public ICRCCUSTGROUPPresenter ResolverICRCCUSTGROUPPresenter()
        {
            ICRCCUSTGROUPPresenter cRCCUSTGROUPPresenter = new CRCCUSTGROUPPresenter();
            return cRCCUSTGROUPPresenter;
        }
        public ISEGMENTPresenter ResolverISEGMENTPresenter()
        {
            ISEGMENTPresenter sEGMENTPresenter = new SEGMENTPresenter();
            return sEGMENTPresenter;
        }
        public ISEGMENT2Presenter ResolverISEGMENT2Presenter()
        {
            ISEGMENT2Presenter sEGMENT2Presenter = new SEGMENT2Presenter();
            return sEGMENT2Presenter;
        }
        //ResolverTransportTypePresenter

        public IMonthlyEntitlementsPresenter ResolverMonthlyEntitlementsPresenter()
        {
           IMonthlyEntitlementsPresenter monthlyEntitlementsPresenter = new MonthlyEntitlementsPresenter();
            return monthlyEntitlementsPresenter;
        }

        public ITransportTypePresenter ResolverTransportTypePresenter()
        {
            ITransportTypePresenter transportTypePresenter = new TransportTypePresenter();
            return transportTypePresenter;
        }



        public IPriceGroupPresenter ResolverPriceGroupPresenter()
        {
            IPriceGroupPresenter priceGroupPresenter = new PriceGroupPresenter();
            return priceGroupPresenter;
        }

        public ICustomerTypePresenter ResolverCustomerTypePresenter()
        {
            ICustomerTypePresenter customerTypePresenter = new CustomerTypePresenter();
            return customerTypePresenter;
        }

        public ICustomerGroupPresenter ResolverCustomerGroupPresenter()
        {
            ICustomerGroupPresenter customerGroupPresenter = new CustomerGroupPresenter();
            return customerGroupPresenter;
        }

        public IIndustryTypePresenter ResolverIndustryTypePresenter()
        {
            IIndustryTypePresenter industryTypePresenter = new IndustryTypePresenter();
            return industryTypePresenter;
        }

        //public IPOItemListPresenter ResolverPOItemListPresenter()
        //{
        //    IPOItemListPresenter pOItemListPresenter = new POItemListPresenter();
        //    return pOItemListPresenter;
        //}

        public IDiscountMatrixMasterPresenter ResolverDiscountMatrixMasterPresenter()
        {
            IDiscountMatrixMasterPresenter discountMatrixMasterPresenter = new DiscountMatrixMasterPresenter();
            return discountMatrixMasterPresenter;
        }
        public ICityTypePresenter ResolverCityTypePresenter()
        {
            ICityTypePresenter cityTypePresenter = new CityTypePresenter();
            return cityTypePresenter;
        }
        public ILodingTypePresenter ResolverLodingTypePresenter()
        {
            ILodingTypePresenter lodingTypePresenter = new LodingTypePresenter();
            return lodingTypePresenter;
        }

        public ILodgingLimitsPresenter ResolverLodgingLimitsPresenter()
        {
            ILodgingLimitsPresenter lodgingLimitsPresenter = new LodgingLimitsPresenter();
            return lodgingLimitsPresenter;
        }

        public IFoodLimitsPresenter ResolverFoodLimitsPresenter()
        {
            IFoodLimitsPresenter foodLimitsPresenter = new FoodLimitsPresenter();
            return foodLimitsPresenter;
        }
        public IModeofTransportPresenter ResolverModeofTransportPresenter()
        {
            IModeofTransportPresenter modeofTransportPresenter = new ModeofTransportPresenter();
            return modeofTransportPresenter;
        }

        public ITourTypePresenter ResolverITourTypePresenter()
        {
            ITourTypePresenter tourTypePresenter = new TourTypePresenter();
            return tourTypePresenter;
        }
        public IMonthlyEntitleMentLimitsPresenter ResolverIMonthlyEntitleMentLimits()
        {
            IMonthlyEntitleMentLimitsPresenter monthlyEntitleMentLimitsPresenter = new MonthlyEntitleMentLimitsPresenter();
            return monthlyEntitleMentLimitsPresenter;
        }
        public IDesignationDataPresenter ResolverIDesignationDataPresenter()
        {
            IDesignationDataPresenter designationDataPresenter = new DesignationDataPresenter();
            return designationDataPresenter;
        }
        public ITourLimtsPresenter ResolverTourLimitsPresenter()
        {
            ITourLimtsPresenter tourLimitsPresenter = new TourLimitsPresenter();
            return tourLimitsPresenter;
        }
        public IFunctionalTeamPresenter ResolverFunctionalTeamPresenter()
        {
            IFunctionalTeamPresenter functionalTeamPresenter = new FunctionalTeamPresenter();
            return functionalTeamPresenter;
        }
        public ICompOffPresenter ResolverCompOffPresenter()
        {
            ICompOffPresenter compOffPresenter = new CompOffPresenter();
            return compOffPresenter;
        }
        public IDealerPOPaymentPresenter ResolverDealerPOPaymentPresenter()
        {
            IDealerPOPaymentPresenter dealerPOPaymentPresenter = new DealerPOPaymentPresenter();
            return dealerPOPaymentPresenter;
        }

        public IClaimsPresenter ResolverClaimsPresenter()
        {
            IClaimsPresenter claimsPresenter = new ClaimsPresenter();
            return claimsPresenter;
        }
        public ICustomerReturnPresenter ResolverCustomerReturnPresenter()
        {
            ICustomerReturnPresenter customerReturnPresenter = new CustomerReturnPresenter();
            return customerReturnPresenter;
        }

        public IBasicSalesPricePresenter ResolverBasicSalesPricePresenter()
        {
            IBasicSalesPricePresenter basicSalesPricePresenter = new BasicSalesPricePresenter();
            return basicSalesPricePresenter;
        }


        public IDealerReplenishmentPresenter ResolverDealerReplenishmentPresenter()//ResolveDealerReplenishmentDataAccess
        {
            IDealerReplenishmentPresenter dealerReplenishmentPresenter = new DealerReplenishmentPresenter();
            return dealerReplenishmentPresenter;
        }
        public IDealerDiscountMatrixPresenter ResolverDealerDiscountMatrixPresenter()//ResolverDealerE1MarginDataAccess
        {
            IDealerDiscountMatrixPresenter dealerDiscountMatrixPresenter = new DealerDiscountMatrixPresenter();
            return dealerDiscountMatrixPresenter;
        }
        public IDealerE1MarginPresenter ResolverDealerE1MarginPresenter()//ResolveDealerReplenishmentDataAccess
        {
            IDealerE1MarginPresenter dealerE1MarginPresenter = new DealerE1MarginPresenter();
            return dealerE1MarginPresenter;
        }


        public ICityMasterPresenter ResolverCityMasterPresenter()//ResolverInvoiceListPresenter
        {
            ICityMasterPresenter cityMasterPresenter = new CityMasterPresenter();
            return cityMasterPresenter;
        }
        public IInvoiceListPresenter ResolverInvoiceListPresenter()//ResolverStockVariancePresenter
        {
            IInvoiceListPresenter invoiceListPresenter = new InvoiceListPresenter();
            return invoiceListPresenter;
        }

        public IStockVariencePresenter ResolverStockVariancePresenter()//ResolverGRListPresenter
        {
            IStockVariencePresenter stockVariancePresenter = new StockVariancePresenter();
            return stockVariancePresenter;
        }
        public IGRListPresenter ResolverGRListPresenter()//ResolverGRListPresenter
        {
            IGRListPresenter grListPresenter = new GRListPresenter();
            return grListPresenter;
        }

        public IBillingListPresenter ResolverBillingListPresenter()
        {
            IBillingListPresenter billingListPresenter = new BillingListPresenter();
            return billingListPresenter;
        }

        public IDebitNoteMasterPresenter ResolverDebitNoteMasterPresenter()
        {
            IDebitNoteMasterPresenter debitNoteMasterPresenter = new DebitNoteMasterPresenter();
            return debitNoteMasterPresenter;
        }

        public IStockMovementReportPresenter ResolverStockMovementReportPresenter()//ResolverUploadSOPresenter
        {
            IStockMovementReportPresenter stockMovementPresenter = new StockMovementReportPresenter();
            return stockMovementPresenter;
        }

        public IUploadSOPresenter ResolverUploadSOPresenter()//ResolverUploadSOPresenter
        {
            IUploadSOPresenter uploadsopresenter = new UploadSOPresenter();
            return uploadsopresenter;
        }
    }
}
