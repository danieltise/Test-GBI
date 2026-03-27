using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.POM.Models
{
    public class IncomingPaymentModel
    {
        public CustomerDetails? CustomerDetails { get; set; }
        public string? T24FTID { get; set; }
        public string? Type { get; set; }
        public string? T24DepartmentCode { get; set; }
        public string? ProcessingDate { get; set; }
        public string? ValueDate { get; set; }
        public string? NostroAccount { get; set; }
        public string? DebitCurrency { get; set; }
        public string? DebitAmount { get; set; }
        public string? CreditCurrency { get; set; }
        public string? CreditAmount { get; set; }
        public string? EURAmount { get; set; }
        public string? TreasuryRate { get; set; }
        public string? Details { get; set; }
        public string? DebitTheirReference { get; set; }
        public string? ChargeCode { get; set; }
        public string? CommissionCurrency { get; set; }
        public string? CommissionAmount { get; set; }
        public string? GBIUetrCode { get; set; }
        public string? MessageType { get; set; }
        public CounterpartyDetails? CounterpartyDetails { get; set; }
        public List<string>? OverrideList { get; set; }
        public string? T24DateTime { get; set; }
        public string? Inputter { get; set; }
        public string? PaymentStatus { get; set; }
    }

    public class CustomerDetails
    {
        public PartyIdentificationDetails PartyIdentificationDetails { get; set; }
        public string CreditAccountT24Number { get; set; }
        public string CreditAccountIBAN { get; set; }
        public CustomerDetails(PartyIdentificationDetails partyIdentificationDetails, string creditAccountT24Number="", string creditAccountIBAN="")
        {
            PartyIdentificationDetails = partyIdentificationDetails;
            CreditAccountT24Number = creditAccountT24Number;
            CreditAccountIBAN = creditAccountIBAN;
        }
    }

    public class PartyIdentificationDetails
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Country { get; set; }
        public string T24CustomerId { get; set; }
        public PartyIdentificationDetails(string name="", string address="", string country="", string t24customerid="")
        {
            Name = name;
            Address = address;
            Country = country;
            T24CustomerId = t24customerid;
        }
    }

    public class CounterpartyDetails
    {
        public OrderingBank OrderingBank { get; set; }
        public List<SenderBank> SenderBankList { get; set; }
        public string AccountNumber { get; set; }
        public PartyIdentificationDetails PartyIdentificationDetails { get; set; }
        public CounterpartyDetails(OrderingBank orderingBank, List<SenderBank> senderBankList, string accountNumber, PartyIdentificationDetails partyDetails)
        {
            OrderingBank = orderingBank;
            SenderBankList = senderBankList;
            AccountNumber = accountNumber;
            PartyIdentificationDetails = partyDetails;
        }
    }

    public class OrderingBank
    {
        public string BankIdentifierCode { get; set; }
        public string BankTypeId { get; set; }
        public string BankType { get; set; }
        public string T24Id { get; set; }
        public PartyIdentificationDetails PartyIdentificationDetails { get; set; }
        public OrderingBank(PartyIdentificationDetails partyDetails, string bankIdentifierCode="", string bankTypeId="0", string bankType="", string t24Id="0")
        {
            BankIdentifierCode = bankIdentifierCode;
            BankTypeId = bankTypeId;
            BankType = bankType;
            T24Id = t24Id;
            PartyIdentificationDetails = partyDetails;
        }
    }

    public class SenderBank
    {
        public string BankIdentifierCode { get; set; }
        public string BankTypeId { get; set; }
        public string BankType { get; set; }
        public string T24Id { get; set; }
        PartyIdentificationDetails PartyIdentificationDetails { get; set; }
        public SenderBank(PartyIdentificationDetails partyDetails, string bankIdentifierCode="", string bankTypeId="0", string bankType="", string t24Id="0")
        {
            PartyIdentificationDetails = partyDetails;
            BankIdentifierCode = bankIdentifierCode;
            BankTypeId = bankTypeId;
            BankType = bankType;
            T24Id = t24Id;
        }
    }
}
