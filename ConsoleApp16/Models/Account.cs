using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16.Models
{
    public class Account
    {
        public delegate void AccountHandler(Account sender, AccountEvenAtgs e);
        public event AccountHandler? Notify;
        public int Sum { get; private set; }
        public string Owner { get; private set; }
        public Account(string owner, int sum)
        {
            Owner = owner;
            Sum = sum;
        }
        public void Put(int sum)
        {
            Sum += sum;
            Notify?.Invoke(this, new AccountEvenAtgs($"Рахунок {Owner} поповнено на  {sum}$", sum));
        }
        public void Take(int sum)
        {
            if (Sum >= sum)
            {
                Sum -= sum;
                Notify?.Invoke(this, new AccountEvenAtgs($"З рахунку {Owner} знято {sum}$", sum));
            }
            else
            {
                Notify?.Invoke(this, new AccountEvenAtgs($"Недостатньо коштів у {Owner}", sum));
            }
        }
        public void PerekasGroshey(int sum, Account account)
        {
            if (Sum >= sum)
            {
                Sum -= sum;
                account.Sum += sum;
                Notify?.Invoke(this, new AccountEvenAtgs(
                    $"Користувач {Owner} відправив користувачу {account.Owner} {sum}$ .\nЗалишок на рахунку у {Owner} = {Sum}$ \nЗалишок на рахунку у {account.Owner} = {account.Sum} $", sum));
            }
            else
            {
                Notify?.Invoke(this, new AccountEvenAtgs($"Недостатньо коштів у {Owner}", sum));
            }
        }
    }
}
