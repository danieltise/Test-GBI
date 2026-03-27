using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.POM.Models;

namespace Project.POM.Data
{
    public static class OutgoingPaymentModelBuilder
    {
        public static OutgoingPaymentModel BuildOutgoingPaymentData()
        {
            PartyIdentificationDetails partyIdentificationDetails = new PartyIdentificationDetails("JHON DOE", "LIBERTY STREET 26 1067LH", "AMSTERDAM", "404097");
            var orderingCustomerDetails = new OrderingCustomerDetails(partyIdentificationDetails, "0709898029");

            PartyIdentificationDetails beneficiaryBankDetails = new PartyIdentificationDetails("LUISA", "VW STREET 67B", "ROMANIA");
            BeneficiaryBank bBank = new BeneficiaryBank(beneficiaryBankDetails, "SW-YAPITRIS", "0", "", "0");
            BeneficiaryCustomerDetails beneficiaryDetails = new BeneficiaryCustomerDetails(bBank, "12345678", beneficiaryBankDetails);

            return new OutgoingPaymentModel()
            {
                OrderingCustomerDetails = orderingCustomerDetails,
                T24FTID = "",
                POMID = "",
                Type = "OT",
                T24DepartmentCode = "129",
                ProcessingDate = DateTime.Now.ToString("yyyy-MM-dd"),
                DebitValueDate = "",
                CreditValueDate = "",
                NostroAccount = "8263126894",
                DebitCurrency = "EUR",
                DebitAmount = "0.15",
                CreditCurrency = "EUR",
                CreditAmount = "0.0",
                EURAmount = "0.1",
                TreasuryRate = "0.4",
                Details = "DETAILS",
                ReceiverInformation = "/BNF/I RECEIVED THE PAYMENT",
                ChargeCode = "OUR",
                CommissionCode = "WAIVE",
                CommissionCurrency = "EUR",
                CommissionAmount = "0.1",
                ReceiverCorrBank = "",
                IntermediaryBank = "EERREEEC",
                PaymentPurpose = "POM",
                BeneficiaryCustomerDetails = beneficiaryDetails,
                OverrideList = null,
                T24DateTime = "",
                Inputter = "SERVICE.GBI",
                PaymentStatus = "",
                PaymentOrigin = "M"
            };
        }

        public static OutgoingPaymentModel BuildOutgoingPaymentEmptyData()
        {
            PartyIdentificationDetails partyIdentificationDetails = new PartyIdentificationDetails("", "", "", "");
            OrderingCustomerDetails orderingCustomerDetails = new OrderingCustomerDetails(partyIdentificationDetails, "");

            PartyIdentificationDetails beneficiaryBankDetails = new PartyIdentificationDetails("", "", "");
            BeneficiaryBank bBank = new BeneficiaryBank(beneficiaryBankDetails, "", "0", "", "0");
            BeneficiaryCustomerDetails beneficiaryDetails = new BeneficiaryCustomerDetails(bBank, "", beneficiaryBankDetails);

            return new OutgoingPaymentModel()
            {
                OrderingCustomerDetails = orderingCustomerDetails,
                T24FTID = "",
                POMID = "",
                Type = "OT",
                T24DepartmentCode = "129",
                ProcessingDate = "2022-07-06",
                DebitValueDate = "2022-07-06",
                CreditValueDate = "2022-07-06",
                NostroAccount = "",
                DebitCurrency = "EUR",
                DebitAmount = "0.0",
                CreditCurrency = "EUR",
                CreditAmount = "0.0",
                EURAmount = "0.0",
                TreasuryRate = "0.0",
                Details = "",
                ReceiverInformation = "",
                ChargeCode = "",
                CommissionCode = "",
                CommissionCurrency = "EUR",
                CommissionAmount = "0.0",
                ReceiverCorrBank = "",
                IntermediaryBank = "",
                PaymentPurpose = "POM",
                BeneficiaryCustomerDetails = beneficiaryDetails,
                OverrideList = null,
                T24DateTime = "",
                Inputter = "SERVICE.GBI",
                PaymentStatus = "OPEN FOR INPUT",
                PaymentOrigin = "M"
            };
        }
    }

    public class OutgoingPaymentData : OutgoingPaymentModel
    {
        public OutgoingPaymentData()
        {
            PartyIdentificationDetails partyIdentificationDetails = new PartyIdentificationDetails("JHON DOE", "LIBERTY STREET 26 1067LH", "AMSTERDAM", "404097");
            OrderingCustomerDetails orderingCustomerDetails = new OrderingCustomerDetails(partyIdentificationDetails, "0709898029");
            this.OrderingCustomerDetails = orderingCustomerDetails;
            T24FTID = "";
            POMID = "";
            Type = "OT";
            T24DepartmentCode = "129";
            ProcessingDate = DateTime.Now.ToString("yyyy-MM-dd");
            DebitValueDate = "";
            CreditValueDate = "";
            NostroAccount = "8263126894";
            DebitCurrency = "EUR";
            DebitAmount = "0.15";
            CreditCurrency = "EUR";
            CreditAmount = "0.0";
            EURAmount = "0.1";
            TreasuryRate = "0.4";
            Details = "DETAILS";
            ReceiverInformation = "/BNF/I RECEIVED THE PAYMENT";
            ChargeCode = "OUR";
            CommissionCode = "WAIVE";
            CommissionCurrency = "EUR";
            CommissionAmount = "0.1";
            ReceiverCorrBank = "";
            IntermediaryBank = "EERREEEC";
            PaymentPurpose = "POM";
            PartyIdentificationDetails beneficiaryBankDetails = new PartyIdentificationDetails("LUISA", "VW STREET 67B", "ROMANIA");
            BeneficiaryBank bBank = new BeneficiaryBank(beneficiaryBankDetails, "SW-YAPITRIS", "0", "", "0");
            BeneficiaryCustomerDetails beneficiaryDetails = new BeneficiaryCustomerDetails(bBank, "12345678", beneficiaryBankDetails);
            this.BeneficiaryCustomerDetails = beneficiaryDetails;
            OverrideList = null;
            T24DateTime = "";
            Inputter = "SERVICE.GBI";
            PaymentStatus = "";
            PaymentOrigin = "M";
        }
    }

    public class OutgoingPaymentEmptyData : OutgoingPaymentModel
    {
        public OutgoingPaymentEmptyData()
        {
            PartyIdentificationDetails partyIdentificationDetails = new PartyIdentificationDetails("NOVZ HVOOZS PZPVR ZNW PZXKZGRNG SSZ", "YVNRYOSNZ MVRKVZ MZH KZVZK SOK NO39", "", "");
            OrderingCustomerDetails orderingCustomerDetails = new OrderingCustomerDetails(partyIdentificationDetails, "0709898673");
            this.OrderingCustomerDetails = orderingCustomerDetails;
            T24FTID = "";
            POMID = "";
            Type = "OT";
            T24DepartmentCode = "129";
            ProcessingDate = "2022-07-06";
            DebitValueDate = "2022-07-06";
            CreditValueDate = "2022-07-06";
            NostroAccount = "";
            DebitCurrency = "EUR";
            DebitAmount = "0.0"; 
            CreditCurrency = "EUR";
            CreditAmount = "0.0";
            EURAmount = "0.0";
            TreasuryRate = "0.0";
            Details = "";
            ReceiverInformation = "";
            ChargeCode = "";
            CommissionCode = "";
            CommissionCurrency = "EUR";
            CommissionAmount = "0.0";
            ReceiverCorrBank = "";
            IntermediaryBank = "";
            PaymentPurpose = "POM";
            PartyIdentificationDetails beneficiaryBankDetails = new PartyIdentificationDetails("", "", "");
            BeneficiaryBank bBank = new BeneficiaryBank(beneficiaryBankDetails, "", "0", "", "0");
            BeneficiaryCustomerDetails beneficiaryDetails = new BeneficiaryCustomerDetails(bBank, "", beneficiaryBankDetails);
            this.BeneficiaryCustomerDetails = beneficiaryDetails;
            OverrideList = null;
            T24DateTime = "";
            Inputter = "SERVICE.GBI";
            PaymentStatus = "OPEN FOR INPUT";
            PaymentOrigin = "M";
        }
    }

    public class OutgoingPaymentDataTRAlert : OutgoingPaymentModel
    {
        public OutgoingPaymentDataTRAlert()
        {
            // 17. Meaningless beneficiary name - TR alert will be triggered by this request
            PartyIdentificationDetails partyIdentificationDetails = new PartyIdentificationDetails("RONOY ORMRTVW", "LIBERTY STREET 26 1067LH", "HROO", "402340");
            OrderingCustomerDetails orderingCustomerDetails = new OrderingCustomerDetails(partyIdentificationDetails, "0771569475");
            this.OrderingCustomerDetails = orderingCustomerDetails;
            T24FTID = "";
            POMID = "";
            Type = "OT";
            T24DepartmentCode = "129";
            ProcessingDate = "2022-07-06";
            DebitValueDate = "2022-07-06";
            CreditValueDate = "2022-07-06";
            NostroAccount = "8263126894";
            DebitCurrency = "EUR";
            DebitAmount = "0.15";
            CreditCurrency = "EUR";
            CreditAmount = "0.0";
            EURAmount = "0.1";
            TreasuryRate = "";
            Details = "DETAILS";
            ReceiverInformation = "/BNF/I RECEIVED THE PAYMENT";
            ChargeCode = "OUR";
            CommissionCode = "WAIVE";
            CommissionCurrency = "EUR";
            CommissionAmount = "0.1";
            ReceiverCorrBank = "";
            IntermediaryBank = "";
            PaymentPurpose = "POM";
            // The TR alert nr 17 is triggered by Beneficiary name set to 'MY CUSTOMER', that is a meaningless word
            PartyIdentificationDetails beneficiaryBankDetails = new PartyIdentificationDetails("MY CUSTOMER", "", "");
            BeneficiaryBank bBank = new BeneficiaryBank(beneficiaryBankDetails, "EEEEEEEE", "0", "", "0");
            BeneficiaryCustomerDetails beneficiaryDetails = new BeneficiaryCustomerDetails(bBank, "12345678", beneficiaryBankDetails);
            this.BeneficiaryCustomerDetails = beneficiaryDetails;
            OverrideList = null;
            T24DateTime = "";
            Inputter = "SERVICE.GBI";
            PaymentStatus = "IN PROGRESS";
            PaymentOrigin = "M";
        }
    }

    public class OutgoingPaymentDataTDDAlert : OutgoingPaymentModel
    {
        public OutgoingPaymentDataTDDAlert()
        {
            //32. Outgoing transaction to a risky counterparty - TDD alert will be triggered by this request
            PartyIdentificationDetails partyIdentificationDetails = new PartyIdentificationDetails("TVZCZM SZRRZU", "LIBERTY STREET 26 1067LH", "AMSTERDAM", "377243");
            OrderingCustomerDetails orderingCustomerDetails = new OrderingCustomerDetails(partyIdentificationDetails, "0709898029");
            this.OrderingCustomerDetails = orderingCustomerDetails;
            T24FTID = "";
            POMID = "";
            Type = "OT";
            T24DepartmentCode = "129";
            ProcessingDate = "2022-07-06";
            DebitValueDate = "2022-07-06";
            CreditValueDate = "2022-07-06"; 
            NostroAccount = "8263126894";
            DebitCurrency = "EUR";
            DebitAmount = "0.15";
            CreditCurrency = "EUR";
            CreditAmount = "0.0";
            EURAmount = "0.15";
            TreasuryRate = "0";
            Details = "DETAILS";
            ReceiverInformation = "/BNF/I RECEIVED THE PAYMENT";
            ChargeCode = "OUR";
            CommissionCode = "WAIVE";
            CommissionCurrency = "EUR";
            CommissionAmount = "0.0";
            ReceiverCorrBank = "";
            IntermediaryBank = "EERREEEC";
            PaymentPurpose = "POM";
            PartyIdentificationDetails beneficiaryBankDetails = new PartyIdentificationDetails("TEST BENEFICIARY", "LIBERTY STREET 26 1067LH", "AMSTERDAM");
            // The 'GAZPLULL' BIC code is in the risky bank list
            BeneficiaryBank bBank = new BeneficiaryBank(beneficiaryBankDetails, "GAZPLULL", "0", "", "0");
            BeneficiaryCustomerDetails beneficiaryDetails = new BeneficiaryCustomerDetails(bBank, "12345678", beneficiaryBankDetails);
            this.BeneficiaryCustomerDetails = beneficiaryDetails;
            OverrideList = null;
            T24DateTime = "";
            Inputter = "SERVICE.GBI";
            PaymentStatus = "IN PROGRESS";
            PaymentOrigin = "M";
        }
    }
}