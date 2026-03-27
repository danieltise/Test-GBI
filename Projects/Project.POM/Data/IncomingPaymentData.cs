using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.POM.Models;

namespace Project.POM.Data
{
    public class IncomingPaymentDataTR1 : IncomingPaymentModel
    {
        public IncomingPaymentDataTR1()
        {
            PartyIdentificationDetails partyDetails = new PartyIdentificationDetails(Constants.INDIVIDUAL_CUSTOMER, "Strada Lalelelor de Martie nr 33", "Romania", "415001");
            CustomerDetails = new CustomerDetails(partyDetails, "5000134249", "NL25UGBI5000134249");
            T24FTID = "FTPomAut";
            Type = "IT";
            T24DepartmentCode = "150";
            ProcessingDate = DateTime.Now.ToString("yyyy-MM-dd");
            ValueDate = DateTime.Now.ToString("yyyy-MM-dd");
            NostroAccount = "8263354536";
            DebitCurrency = "EUR";
            DebitAmount = "12345678";
            CreditCurrency = "EUR";
            CreditAmount = "12345678";
            EURAmount = "12345678";
            TreasuryRate = "0";
            Details = "Tara si ISO gresit.Pending PS si Alerta1.";
            DebitTheirReference = "-";
            ChargeCode = "OUR";
            CommissionCurrency = "USD";
            CommissionAmount = "1";
            GBIUetrCode = "L28d856c - 8685 - 1234 - b86e - c8d06f59f5GH";
            MessageType = "MT103";
            PartyIdentificationDetails oBankDetails = new PartyIdentificationDetails();
            OrderingBank oBank = new OrderingBank(oBankDetails, "ABNAIT2AXXX", "0", "INWSENDBIC", "0");
            PartyIdentificationDetails sBankDetails = new PartyIdentificationDetails();
            SenderBank sBank = new SenderBank(sBankDetails, "BNPAGB22XXX", "0", "INWSENDBIC", "0");
            List<SenderBank> sBankList = new List<SenderBank> {sBank};
            PartyIdentificationDetails counterpartyDetails = new PartyIdentificationDetails("MURZT ZTZY", "IU SUPERB STREET 44 M, IATLY", "IT", "");
            CounterpartyDetails = new CounterpartyDetails(oBank, sBankList, "020007477015", counterpartyDetails);
            OverrideList = null;
            T24DateTime = "";
            Inputter = "SERVICEGBI";
            PaymentStatus = "";
        }
    }

    public class IncomingPaymentDataNoAlert : IncomingPaymentModel
    {
        public IncomingPaymentDataNoAlert()
        {
            PartyIdentificationDetails partyDetails = new PartyIdentificationDetails(Constants.INDIVIDUAL_CUSTOMER, "Strada Lalelelor de Martie nr 33", "ROMANIA", "400344");
            this.CustomerDetails = new CustomerDetails(partyDetails, "0709931425", "NL74UGBI0709931425");
            this.T24FTID = "FTPomAut";
            this.Type = "IT";
            this.T24DepartmentCode = "129";
            this.ProcessingDate = DateTime.Now.ToString("yyyy-MM-dd");
            this.ValueDate = DateTime.Now.ToString("yyyy-MM-dd");
            this.NostroAccount = "8263312388";
            this.DebitCurrency = "EUR";
            this.DebitAmount = "55";
            this.CreditCurrency = "EUR";
            this.CreditAmount = "55";
            this.EURAmount = "55";
            this.TreasuryRate = "0";
            this.Details = "Check no alert";
            this.DebitTheirReference = "-";
            this.ChargeCode = "SHA";
            this.CommissionCurrency = "USD";
            this.CommissionAmount = "1";
            this.GBIUetrCode = "L28d856c-8685-1234-b86e-c8d06f59f5GH";
            this.MessageType = "MT103";
            PartyIdentificationDetails oBankDetails = new PartyIdentificationDetails("", "Liberty street, 234-12, Amsterdam", "AMSTERDAM");
            OrderingBank oBank = new OrderingBank(oBankDetails, "ATBANL2AXXX", "0", "INWSENDBIC", "0");
            PartyIdentificationDetails sBankDetails = new PartyIdentificationDetails("","","");
            SenderBank sBank = new SenderBank(sBankDetails, "ATBANL2AXXX", "0", "INWSENDBIC", "0");
            List<SenderBank> sBankList = new List<SenderBank> { sBank };
            PartyIdentificationDetails counterpartyDetails = new PartyIdentificationDetails("MURZT ZTZY", "PORTUGAL KVRZVRSGR Street 468-474", "Portugal", "");
            this.CounterpartyDetails = new CounterpartyDetails(oBank, sBankList, "020007477015", counterpartyDetails);
            this.OverrideList = null;
            this.T24DateTime = "";
            this.Inputter = "SERVICEGBI";
            this.PaymentStatus = "";
        }
    }

    public class IncomingPaymentDataTRAlert : IncomingPaymentModel
    {
        public IncomingPaymentDataTRAlert()
        {
            // 16. Incoming TR - Any bank (ordering or intermediary)  is Restricted 
            PartyIdentificationDetails partyDetails = new PartyIdentificationDetails(Constants.INDIVIDUAL_CUSTOMER, "Strada Lalelelor de Martie nr 33", "Romania", "400344");
            this.CustomerDetails = new CustomerDetails(partyDetails, "0709931425", "NL74UGBI0709931425");
            this.T24FTID = "FTPomAut";
            this.Type = "IT";
            this.T24DepartmentCode = "129";
            this.ProcessingDate = DateTime.Now.ToString("yyyy-MM-dd");
            this.ValueDate = DateTime.Now.ToString("yyyy-MM-dd");
            this.NostroAccount = "8263312388";
            this.DebitCurrency = "EUR";
            this.DebitAmount = "55";
            this.CreditCurrency = "EUR";
            this.CreditAmount = "55";
            this.EURAmount = "55";
            this.TreasuryRate = "0";
            this.Details = "Check TR alert";
            this.DebitTheirReference = "-";
            this.ChargeCode = "SHA";
            this.CommissionCurrency = "USD";
            this.CommissionAmount = "1";
            this.GBIUetrCode = "L28d856c-8685-1234-b86e-c8d06f59f5GH";
            this.MessageType = "MT103";
            PartyIdentificationDetails oBankDetails = new PartyIdentificationDetails("", "Liberty street, 234-12, Abu Dhabi", "ABU DHABI");
            OrderingBank oBank = new OrderingBank(oBankDetails, "ARAIAEADAUH", "0", "", "0");
            PartyIdentificationDetails sBankDetails = new PartyIdentificationDetails("", "", "");
            SenderBank sBank = new SenderBank(sBankDetails, "ATBANL2AXXX", "0", "", "0");
            List<SenderBank> sBankList = new List<SenderBank> { sBank };
            PartyIdentificationDetails counterpartyDetails = new PartyIdentificationDetails("MURZT ZTZY", "PORTUGAL KVRZVRSGR Street 468-474", "Portugal", "");
            this.CounterpartyDetails = new CounterpartyDetails(oBank, sBankList, "020007477015", counterpartyDetails);
            this.OverrideList = null;
            this.T24DateTime = "";
            this.Inputter = "SERVICEGBI";
            this.PaymentStatus = "";
        }
    }

    public class IncomingPaymentDataTDDAlert : IncomingPaymentModel
    {
        public IncomingPaymentDataTDDAlert()
        {
            // 28. Incoming TDD - Incoming transaction from Increased Monitoring country
            PartyIdentificationDetails partyDetails = new PartyIdentificationDetails(Constants.INDIVIDUAL_CUSTOMER, "Strada Lalelelor de Martie nr 33", "Romania", "400344");
            this.CustomerDetails = new CustomerDetails(partyDetails, "0709931425", "NL74UGBI0709931425");
            this.T24FTID = "FTPomAut";
            this.Type = "IT";
            this.T24DepartmentCode = "129";
            this.ProcessingDate = DateTime.Now.ToString("yyyy-MM-dd");
            this.ValueDate = DateTime.Now.ToString("yyyy-MM-dd");
            this.NostroAccount = "8263312388";
            this.DebitCurrency = "EUR";
            this.DebitAmount = "55";
            this.CreditCurrency = "EUR";
            this.CreditAmount = "55";
            this.EURAmount = "55";
            this.TreasuryRate = "0";
            this.Details = "Check TDD alert";
            this.DebitTheirReference = "-";
            this.ChargeCode = "SHA";
            this.CommissionCurrency = "USD";
            this.CommissionAmount = "1";
            this.GBIUetrCode = "L28d856c-8685-1234-b86e-c8d06f59f5GH";
            this.MessageType = "MT103";
            PartyIdentificationDetails oBankDetails = new PartyIdentificationDetails("", "Liberty street, 234-12, Russia", "RUSSIAN FEDERATION");
            OrderingBank oBank = new OrderingBank(oBankDetails, "UGBIRU3A", "0", "INWSENDBIC", "0");
            PartyIdentificationDetails sBankDetails = new PartyIdentificationDetails("", "", "");
            SenderBank sBank = new SenderBank(sBankDetails, "ATBANL2AXXX", "0", "INWSENDBIC", "0");
            List<SenderBank> sBankList = new List<SenderBank> { sBank };
            PartyIdentificationDetails counterpartyDetails = new PartyIdentificationDetails("MURZT ZTZY", "PORTUGAL KVRZVRSGR Street 468-474", "Portugal", "");
            this.CounterpartyDetails = new CounterpartyDetails(oBank, sBankList, "020007477015", counterpartyDetails);
            this.OverrideList = null;
            this.T24DateTime = "";
            this.Inputter = "SERVICEGBI";
            this.PaymentStatus = "";
        }
    }
}
