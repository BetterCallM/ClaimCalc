using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClaimCalc
{


	public class Calc
	{
		public DateTime COStart { get; set; }  // дата направления судебнго приказа
		public DateTime CODEnd { get; set; } // дата отмены судебного приказа
		public DateTime DebtStart { get; set; } // дата начала периода задолженности
		public DateTime DebtEnd { get; set; } // дата окончания периода задолженности
		public DateTime ClaimDay { get; set; } //дата направления иска
	   
		
			 		
		public string СOlength {get; set;} //количество дней действия судебного приказа

		public string Res ()
		{
									
			DateTime commonTimeCO;  // срок исковой давности плюс 6 месяцев
			DateTime commonTime= ClaimDay.AddYears(-3); // общий срок исковой давности

			string _res = string.Empty;

			Nullable<DateTime> CTimeRes = null;
			Nullable<DateTime> _codaysres = null;

			TimeSpan CODays = CODEnd - COStart;  //разница между судебным приказом

			СOlength = CODays.ToString("dd");

			int mounthsRes = GetTotalMonthsFrom(ClaimDay, CODEnd);


			if (COStart >= CODEnd || DebtStart >= DebtEnd || ClaimDay < DebtEnd || ClaimDay < CODEnd) return _ = "Ошибка введенных дат";
					

				bool checkCO = mounthsRes <= 6;

				if (checkCO)
				{
					CTimeRes = COStart.AddYears(-3);

				}

				bool checkCT = commonTime <= DebtStart; // дата -3 года раньше чем начало периода

				bool CTimeResNull = CTimeRes != null; // подано в срок 6 месяцев после отмены суд приказа

				bool checkDSCres =
					checkCT == false
					&& CTimeResNull
					&& DebtStart >= CTimeRes; // -3 года и 6 месяцев раньше начала периода, иск подан в 6 месяцев 

				bool checkDSCres1 =
					checkCT == false
					&& CTimeResNull
					&& CTimeRes > DebtStart
					&& CTimeRes < DebtEnd;
				if (checkDSCres1)
				{
					var res = COStart.AddYears(-3);
					var res1 = ClaimDay.AddMonths(6 - mounthsRes);
					_res = "Не весь период в пределах срока исковой давности. " +
						"Период срока исковой давности, с учётом подачи искового заявления в пределах 6 месяцев после отмены судебного приказа, " +
						 "cоставляет" + " c " + res.ToString("D") + " по " + res1.ToString("D");

				}


				if (checkCT == false && checkDSCres == false && checkDSCres1 == false)
				{
					_codaysres = commonTime - CODays;
				}

				bool CODaysresStart =
					checkDSCres == false
					&& checkDSCres1 == false
					&& _codaysres <= DebtStart
					&& _codaysres != null; // срок исковой и время действия сп раньше начала периода

				bool CODaysresEnd =
					checkDSCres == false
					&& checkDSCres1 == false
					&& _codaysres <= DebtEnd
					&& _codaysres != null;

				bool COSDebEnd =
					checkCT == false
					&& checkDSCres == false
					&& checkDSCres1 == false
					&& CODaysresStart == false
					&& CODaysresEnd == false
					&& COStart > DebtEnd.AddYears(3);

				if (COSDebEnd)
				{
					var res1 = DebtEnd.AddYears(3);

					_res = "С учетом даты направления искового заявления - " +
					 ClaimDay.ToString("D") +
					 " Заявленного периода задолженности с " + DebtStart.ToString("D") +
					 " по " + DebtEnd.ToString("D") +
					 " Срок исковой давности для взыскания указанной задолженности истек " + res1.ToString("D");
				}

				bool ElseRes =
					checkCT == false
					&& checkDSCres == false
					&& checkDSCres1 == false
					&& CODaysresStart == false
					&& CODaysresEnd == false
					&& COSDebEnd == false;

				if (checkCT)
				{
					var res = DebtStart.AddYears(3);
					_res = "Весь период задолженности в пределах срока исковой давности. " +
						"Период срока исковой давности составляет c " + DebtStart.ToString("D") + " по " + res.ToString("D"); //исправить конечную дату
				}
				if (checkDSCres)
				{
					var res = CODEnd.AddMonths(6);
					var res1 = COStart.AddYears(-3);
					_res = "Весь период задолженности в пределах срока исковой давности " +
						"(с учётом подачи искового заявления в течении 6 " +
						"месяцев с даты отмены судебного приказа) " +
						"Период срока исковой давности составляет c " + res1.ToString("D") + " по " + res.ToString("D"); //исправить конечную дату
				}
				if (CODaysresEnd)
				{
					DateTime res = (DateTime)_codaysres;
					var res1 = DebtStart.AddYears(3) + CODays;
					_res = "Весь период задолженности в пределах срока исковой давности  " +
						"(с учётом времени действия судебного приказа - " + CODays.ToString("dd") + " дней)" +
						"Период срока исковой давности составляет c " + DebtStart.ToString("D") + " по " + res1.ToString("D"); //исправить конечную дату
				}

				if (CODaysresStart == false && CODaysresEnd)

				{
					DateTime res = (DateTime)_codaysres;
					_res = "Не весь период в пределах срока исковой давности. " +
						"Период срока исковой давности с учётом времени " +
						"действия судебного приказа  - " + CODays.ToString("dd") + " дней, " + "cоставляет" + " c " + res.ToString("D") + " по " + ClaimDay.ToString("D"); //исправить конечную дату
				}

				if (ElseRes)
				{
					DateTime res1 = new DateTime();
					DateTime res = new DateTime();
					res = (DateTime)_codaysres;
					//DebtEnd.AddYears(3) + CODays;

					res1 = DebtEnd.AddYears(3) + CODays;

					_res = "С учетом даты направления искового заявления - " +
						ClaimDay.ToString("D") +
						" Заявленного периода задолженности с " + DebtStart.ToString("D") +
						" по " + DebtEnd.ToString("D") +
						" Времени действия судебного приказа с " + COStart.ToString("D") +
						" по " + CODEnd.ToString("D") +
						" (" + CODays.ToString("dd") + " дней)" +
						" .Срок исковой давности для взыскания указанной задолженности истек " + res1.ToString("D"); // добавить больше окончаний и указывать срок когда исковая давность истекла
				}

			

			return _res;
		}


		private static int GetTotalMonthsFrom(DateTime dt1, DateTime dt2)
		{
			DateTime earlyDate = (dt1 > dt2) ? dt2.Date : dt1.Date;
			DateTime lateDate = (dt1 > dt2) ? dt1.Date : dt2.Date;

			// Start with 1 month's difference and keep incrementing
			// until we overshoot the late date
			int monthsDiff = 1;
			while (earlyDate.AddMonths(monthsDiff) <= lateDate)
			{
				monthsDiff++;
			}

			return monthsDiff - 1;
		}


	}
}
