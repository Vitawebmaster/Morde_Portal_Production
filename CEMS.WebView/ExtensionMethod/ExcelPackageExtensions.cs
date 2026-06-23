using System;
using OfficeOpenXml;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using CEMS.DTO.Invoice;
using CEMS.DTO.AccountStatement;
using CEMS.DTO.SalesOrderUpload;
using CEMS.DTO.ExcelUpoad;
using CEMS.DTO.BasicPriceExcel;
using CEMS.DTO.BasicsalePriceExcel;
using CEMS.DTO.FreightlistExcel;
using CEMS.DTO.QuickSaleUpload;
using CEMS.DTO.CustomerMasterUpload;
using CEMS.DTO;
using CEMS.DTO.PricingMasterExcel;

namespace CEMS.Test.ExtensionMethod
{
    public static class ExcelPackageExtensions
    {
        public static DataTable ToDataTable(this ExcelPackage package)
        {
            ExcelWorksheet workSheet = package.Workbook.Worksheets.First();
            DataTable table = new DataTable();
            foreach (var firstRowCell in workSheet.Cells[1, 1, 1, workSheet.Dimension.End.Column])
            {
                table.Columns.Add(firstRowCell.Text.Trim());
            }

            for (var rowNumber = 2; rowNumber <= workSheet.Dimension.End.Row; rowNumber++)
            {
                var row = workSheet.Cells[rowNumber, 1, rowNumber, workSheet.Dimension.End.Column];
                var newRow = table.NewRow();
                foreach (var cell in row)
                {
                    if (cell.Text.ToUpper().Trim() != "Invoice Header Data")
                        newRow[cell.Start.Column - 1] = cell.Text;
                }
                table.Rows.Add(newRow);
            }
            return table;
        }

        public static List<AccountStatementForCloseItemDTo> ValidateAndGenerateCloseAccountListFromDataTable(DataTable table)
        {
            var result = new List<AccountStatementForCloseItemDTo>();
            try
            {
                foreach (var item in table.Rows)
                {
                    result.Add(new AccountStatementForCloseItemDTo((DataRow)(item)));                    
                }
            }
            catch (Exception ex)
            {                
                throw ex;
            }

            return result;
        }

        public static List<AccountStatementForOpenItemDto> ValidateAndGenerateOpenAccountListFromDataTable(DataTable table)
        {
            var result1 = new List<AccountStatementForOpenItemDto>();
            try
            {
                foreach (var item in table.Rows)
                {
                    result1.Add(new AccountStatementForOpenItemDto((DataRow)(item)));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result1;
        }


        public static List<SODatadto> ValidateAndUpFromDataTable(DataTable table)
        {
            var result1 = new List<SODatadto>();
            try
            {
                foreach (var item in table.Rows)
                {
                    result1.Add(new SODatadto((DataRow)(item)));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result1;
        }


        public static InvoiceDto ValidateAndGenerateListFromDataTable(DataTable table)
        {
            var invoice = new InvoiceDto();
            invoice.InvoiceInformation = new List<InvoiceHeaderDto>();
            try
            {
                foreach (var item in table.Rows)
                {
                    var row = (DataRow)item;
                    var invoiceNumber = row["SAP Invoice No"].ToString().Trim().ToUpper();

                    if (IsInvoiceHeaderAdded(invoice.InvoiceInformation, invoiceNumber))
                    {
                        var obj = invoice.InvoiceInformation.Where(hdr => hdr.InvoiceNo.Trim().ToUpper() == invoiceNumber).First();
                        obj.InvoiceDetails.Add(new InvoiceDetailsDto((DataRow)item,obj.InvoiceType));
                    }
                    else
                    {
                        invoice.InvoiceInformation.Add(new InvoiceHeaderDto((DataRow)item));
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return invoice;

        }

        public static List<CustomerMasterUploadDTO> ValidateAndUploadfromCustomerExcel(DataTable table)
        {
            var result1 = new List<CustomerMasterUploadDTO>();
            try
            {
                foreach (var item in table.Rows)
                {
                    result1.Add(new CustomerMasterUploadDTO((DataRow)(item)));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result1;
        }

        public static Quickdto ValidateAndUploadfromDt(DataTable table)
        {
            var result1 = new Quickdto();

            result1.QuickSaleinformation = new List<QuickSalesHeader>();
            try
            {
                //foreach (var item in table.Rows)
                //{
                //    result1.Add(new QuickSaleDto((DataRow)(item)));
                //}

                foreach (var item in table.Rows)
                {
                    var row = (DataRow)item;

                    var invoiceNumber = row["Invoice #"].ToString().Trim().ToUpper();

                    if (IsQuickSaleHeaderAdded(result1.QuickSaleinformation, invoiceNumber))
                    {
                        var obj = result1.QuickSaleinformation.Where(hdr => hdr.InvoiceNo.Trim().ToUpper() == invoiceNumber).First();
                       obj.SODetails.Add(new QuickSaleDto((DataRow)item));
                    }
                    else
                    {
                        result1.QuickSaleinformation.Add(new QuickSalesHeader((DataRow)item));
                    }
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result1;
        }

        public static List<ExcelUploadDTO> ValidateUpFromDataTable(DataTable table)
        {
            var result1 = new List<ExcelUploadDTO>();
            try
            {
                foreach (var item in table.Rows)
                {
                    result1.Add(new ExcelUploadDTO((DataRow)(item)));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result1;
        }

        public static List<BasicpriceuploadDTO> ValidateUpFromDataTable1(DataTable table)
        {
            var result1 = new List<BasicpriceuploadDTO>();
            try
            {
                foreach (var item in table.Rows)
                {
                    result1.Add(new BasicpriceuploadDTO((DataRow)(item)));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result1;
        }


        public static List<BasicsalepriceuploadDTO> ValidateUpFromDataTable2(DataTable table)
        {
            var result1 = new List<BasicsalepriceuploadDTO>();
            try
            {
                foreach (var item in table.Rows)
                {
                    result1.Add(new BasicsalepriceuploadDTO((DataRow)(item)));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result1;
        }


        public static List<FreightlistExcelDTO> ValidateUpFromDataTable3(DataTable table)
        {
            var result1 = new List<FreightlistExcelDTO>();
            try
            {
                foreach (var item in table.Rows)
                {
                    result1.Add(new FreightlistExcelDTO((DataRow)(item)));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result1;
        }

        //Stock Upload

        public static List<StockUploadDTO> ValidateAndUploadstock(DataTable table)
        {
            var result2 = new List<StockUploadDTO>();

            try
            {
                foreach (var item in table.Rows)
                {

                    result2.Add(new StockUploadDTO((DataRow)(item)));

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result2;
            // throw new NotImplementedException();
        }

        private static bool IsInvoiceHeaderAdded(List<InvoiceHeaderDto> list, string invoiceNumber)
        {
            return list.Any(hdr => hdr.InvoiceNo.Trim().ToUpper() == invoiceNumber);
        }


       

        private static bool IsQuickSaleHeaderAdded(List<QuickSalesHeader> list, string invoiceNumber)
        {
            return list.Any(hdr => hdr.InvoiceNo.Trim().ToUpper() == invoiceNumber);
        }


        public static List<PricingMasterUploadDTO> ValidatePricingFromDataTable1(DataTable table)
        {
            var result1 = new List<PricingMasterUploadDTO>();
            try
            {
                foreach (var item in table.Rows)
                {
                    result1.Add(new PricingMasterUploadDTO((DataRow)(item)));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result1;
        }

    }
}