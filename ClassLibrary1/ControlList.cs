using System;
using System.Collections.Generic;

namespace FlightClasses
{
    public class ControlList
    {
        private readonly List<Receipts> _receipt;
        private readonly List<Actions> _action; // ✅ Исправлено: теперь это твой класс Actions

        public ControlList()
        {
            _receipt = new List<Receipts>();
            _action = new List<Actions>();
        }

        public void AddReceipt(Receipts receipt)
        {
            _receipt.Add(receipt);
        }

        public void AddReceipts(Receipts newReceipts)
        {
            _receipt.Add(newReceipts);
        }

        public void AddAction(Actions action)
        {
            _action.Add(action);
        }

        public List<Receipts> GetReceipts()
        {
            return _receipt;
        }

        public List<Actions> GetAction()
        {
            return _action;
        }
    }
}
