using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.POM.Data;

namespace Project.POM.Models
{
    public class OutgoingPaymentModel
    {
        public OrderingCustomerDetails? OrderingCustomerDetails { get; set; }
        public string? T24FTID { get; set; }
        public string? POMID { get; set; }
        public string? Type { get; set; }
        public string? T24DepartmentCode { get; set; }
        public string? ProcessingDate { get; set; }
        public string? DebitValueDate { get; set; }
        public string? CreditValueDate { get; set; }
        public string? NostroAccount { get; set; }
        public string? DebitCurrency { get; set; }
        public string? DebitAmount { get; set; }
        public string? CreditCurrency { get; set; }
        public string? CreditAmount { get; set; }
        public string? EURAmount { get; set; }
        public string? TreasuryRate { get; set; }
        public string? Details { get; set; }
        public string? ReceiverInformation { get; set; }
        public string? ChargeCode { get; set; }
        public string? CommissionCode { get; set; }
        public string? CommissionCurrency { get; set; }
        public string? CommissionAmount { get; set; }
        public string? ReceiverCorrBank { get; set; }
        public string? IntermediaryBank { get; set; }
        public string? PaymentPurpose { get; set; }
        public BeneficiaryCustomerDetails? BeneficiaryCustomerDetails { get; set; }
        public List<string>? OverrideList { get; set; }
        public string? T24DateTime { get; set; }
        public string? Inputter { get; set; }
        public string? PaymentStatus { get; set; }
        public string? PaymentOrigin { get; set; }
    }

    public class OrderingCustomerDetails
    {
        public PartyIdentificationDetails PartyIdentificationDetails { get; set; }
        public string DebitAccountNumber { get; set; }
        public OrderingCustomerDetails(PartyIdentificationDetails partyIdentificationDetails, string debitAccountNumber="")
        {
            PartyIdentificationDetails = partyIdentificationDetails;
            DebitAccountNumber = debitAccountNumber;
        }
    }

    public class BeneficiaryCustomerDetails
    {
        public BeneficiaryBank BeneficiaryBank { get; set; }
        public string AccountNumber { get; set; }
        public PartyIdentificationDetails PartyIdentificationDetails { get; set; }
        public BeneficiaryCustomerDetails(BeneficiaryBank beneficiaryBank, string accountNumber, PartyIdentificationDetails partyDetails)
        {
            BeneficiaryBank = beneficiaryBank;
            AccountNumber = accountNumber;
            PartyIdentificationDetails = partyDetails;
        }
    }

    public class BeneficiaryBank
    {
        public string BankIdentifierCode { get; set; }
        public string BankTypeId { get; set; }
        public string BankType { get; set; }
        public string T24Id { get; set; }
        public PartyIdentificationDetails PartyIdentificationDetails { get; set; }
        public BeneficiaryBank(PartyIdentificationDetails partyDetails, string bankIdentifierCode="", string bankTypeId="0", string bankType="", string t24Id="0")
        {
            BankIdentifierCode = bankIdentifierCode;
            BankTypeId = bankTypeId;
            BankType = bankType;
            T24Id = t24Id;
            PartyIdentificationDetails = partyDetails;
        }
    }
}
