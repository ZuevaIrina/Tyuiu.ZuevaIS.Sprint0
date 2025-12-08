using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.ZuevaIS.Sprint0.Task2.V0.Lib;
namespace Tyuiu.ZuevaIS.Sprint0.Task2.V0.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void checkGetMessageValid();
        {
            //Область создания методов тетирования,методов из библеотеки
            var name = "Игорь";
            var res = DataService.GetMessage(name);

        //Вызываем класс Assert и метод AreEqual
        Assert.AreEqual("Привет, Игорь",)
        }
    }
}
