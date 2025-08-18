using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System;
using System.IO;
using OpenQA.Selenium.Support.UI;
using System.Threading;
using SeleniumExtras.WaitHelpers;

namespace gamedestore_pruebas_aut
{
    [TestFixture]
    public class GamedestoreTests
    {
#pragma warning disable NUnit1032
        private IWebDriver driver;
#pragma warning restore NUnit1032
        private ExtentReports extent;
        private ExtentTest test;

      

        [OneTimeSetUp]
        public void GlobalSetup()
        {
            
            string projectDirectory = Directory.GetParent(TestContext.CurrentContext.TestDirectory).Parent.Parent.FullName;
          
            string reportPath = Path.Combine(projectDirectory, "test-report.html");

            var htmlReporter = new ExtentSparkReporter(reportPath);
         
            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);
        }

        [OneTimeTearDown]
        public void GlobalTeardown()
        {
          
            if (extent != null)
            {
                extent.Flush();
            }
        }

        

        [SetUp]
        public void Setup()
        {
            
            driver = new EdgeDriver();
            driver.Manage().Window.Maximize();
        }

        [TearDown]
        public void Teardown()
        {
           
            Thread.Sleep(10000);

            
            if (driver != null)
            {
                driver.Quit();
            }
        }

        

        [Test, Order(1)]
        public void PruebaDeRegistroAdmin()
        {
            test = extent.CreateTest("Prueba de registro de administrador", "Verifica que un nuevo usuario pueda registrarse con el rol de admin");

            string correoUnico = $"admin_test_{DateTime.Now:yyyyMMdd_HHmmss}@test.com";

            try
            {
                driver.Navigate().GoToUrl("https://localhost:7113/Cuenta/Registro");
                test.Log(Status.Info, "Navegando a la pagina de registro");
                TomarCaptura("Registro_Pagina");

                driver.FindElement(By.Id("Usuario_nombreusuario")).SendKeys("testadmin");
                driver.FindElement(By.Id("Usuario_correo")).SendKeys(correoUnico);
                driver.FindElement(By.Id("Usuario_contrasena")).SendKeys("prueba123");

                var selectElement = new SelectElement(driver.FindElement(By.Id("Usuario_Rol")));
                selectElement.SelectByValue("Administrador");

                test.Log(Status.Info, "Formulario de registro llenado como admin");
                TomarCaptura("Registro_FormularioLleno");

                driver.FindElement(By.CssSelector("button[type='submit']")).Click();
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

                Assert.AreEqual("https://localhost:7113/Cuenta/Login", driver.Url, "No se redirigio a la pagina de login despues del registro");
                test.Log(Status.Pass, "Registro de administrador exitoso!!");
                TomarCaptura("Registro_Exitoso");
            }
            catch (Exception ex)
            {
                test.Log(Status.Fail, $"La prueba de registro fallo: {ex.Message}");
                TomarCaptura("Registro_Error");
                Assert.Fail();
            }
        }

        [Test, Order(2)]
        public void PruebaDeLoginAdmin()
        {
            test = extent.CreateTest("Prueba de Login como admin", "Verifica que un usuario administrador pueda iniciar sesion correctamente");

            string emailadmin = "jarelyn@gmail.com";
            string contrasenaadmin = "prueba";

            try
            {
                driver.Navigate().GoToUrl("https://localhost:7113/Cuenta/Login");
                test.Log(Status.Info, "Navegando a la pagina de login");
                TomarCaptura("Login_Pagina");

                driver.FindElement(By.Id("Input_Correo")).SendKeys(emailadmin);
                driver.FindElement(By.Id("Input_Contrasena")).SendKeys(contrasenaadmin);
                test.Log(Status.Info, "Ingresando credenciales de administrador");
                TomarCaptura("Login_Credenciales");

                driver.FindElement(By.CssSelector("button[type='submit']")).Click();
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

                var saludo = driver.FindElement(By.PartialLinkText("Hola,"));
                Assert.IsTrue(saludo.Text.Contains("Hola,"), "El saludo de bienvenida no se encontro...");
                test.Log(Status.Pass, "Inicio de sesion exitoso!!");
                TomarCaptura("Login_Exitoso");
            }
            catch (Exception ex)
            {
                test.Log(Status.Fail, $"La prueba fallo con el error: {ex.Message}");
                TomarCaptura("Login_Error");
                Assert.Fail();
            }
        }

        [Test, Order(3)]
        public void PruebaCrearEditarYEliminarJuego()
        {
            test = extent.CreateTest("Prueba de CRUD de juego", "para verificar el flujo completo de crear, editar y eliminar un juego.");

            string emailadmin = "jarelyn@gmail.com";
            string contrasenaadmin = "prueba";
            string nombrejuego = $"JuegoCRUD_{DateTime.Now:HHmmss}";
            string nombreeditado = $"{nombrejuego}_Editado";

            try
            {
                
                driver.Navigate().GoToUrl("https://localhost:7113/Cuenta/Login");
                driver.FindElement(By.Id("Input_Correo")).SendKeys(emailadmin);
                driver.FindElement(By.Id("Input_Contrasena")).SendKeys(contrasenaadmin);
                driver.FindElement(By.CssSelector("button[type='submit']")).Click();
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
                test.Log(Status.Info, "Login como administrador realizado!");

                
                driver.Navigate().GoToUrl("https://localhost:7113/Juegos/Index");
                driver.FindElement(By.LinkText("Añadir nuevo juego")).Click();
                driver.FindElement(By.Id("Juego_nombre")).SendKeys(nombrejuego);
                driver.FindElement(By.Id("Juego_descripcion")).SendKeys("Descripcion CRUD");
                driver.FindElement(By.Id("Juego_precio")).SendKeys("10");
                driver.FindElement(By.Id("Juego_fechalanzamiento")).SendKeys("01/01/2025");
                driver.FindElement(By.Id("Juego_genero")).SendKeys("CRUD");
                driver.FindElement(By.Id("Juego_imagenurl")).SendKeys("https://via.placeholder.com/150");
                driver.FindElement(By.CssSelector("button[type='submit']")).Click();
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
                Assert.IsTrue(driver.FindElement(By.TagName("table")).Text.Contains(nombrejuego), "El juego creado no se encontro....");
                test.Log(Status.Pass, "Paso crear exitoso!!");
                TomarCaptura("CRUD_Crear_Exitoso");
                Thread.Sleep(2000); 

                
                driver.FindElement(By.XPath($"//td[contains(text(),'{nombrejuego}')]/following-sibling::td/div/a[@title='Editar']")).Click();
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
                var campoNombre = driver.FindElement(By.Id("Juego_nombre"));
                campoNombre.Clear();
                campoNombre.SendKeys(nombreeditado);
                driver.FindElement(By.CssSelector("button[type='submit']")).Click();
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
                Assert.IsTrue(driver.FindElement(By.TagName("table")).Text.Contains(nombreeditado), "El juego editado no se encontro...");
                test.Log(Status.Pass, "Paso editar exitoso!!");
                TomarCaptura("CRUD_Editar_Exitoso");
                Thread.Sleep(2000); 

                
                driver.FindElement(By.XPath($"//td[contains(text(),'{nombreeditado}')]/following-sibling::td/div/a[@title='Eliminar']")).Click();
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
                driver.FindElement(By.CssSelector("button.btn-danger")).Click();
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
                Assert.IsFalse(driver.FindElement(By.TagName("body")).Text.Contains(nombreeditado), "El juego eliminado todavia se encuentra en la pagina...");
                test.Log(Status.Pass, "Paso eliminar exitoso.");
                TomarCaptura("CRUD_Eliminar_Exitoso");
            }
            catch (Exception ex)
            {
                test.Log(Status.Fail, $"La prueba CRUD fallo: {ex.Message}");
                TomarCaptura("CRUD_Error");
                Assert.Fail();
            }
        }

        [Test, Order(4)]
        public void PruebaFlujoDeCompra()
        {
            test = extent.CreateTest("Prueba de flujo de compra", "para verificar que un usuario pueda añadir un juego al carrito y simular la compra");

            string emailcliente = "prueba@gmail.com"; 
            string contrasenacliente = "prueba";

            try
            {
                
                driver.Navigate().GoToUrl("https://localhost:7113/Cuenta/Login");
                driver.FindElement(By.Id("Input_Correo")).SendKeys(emailcliente);
                driver.FindElement(By.Id("Input_Contrasena")).SendKeys(contrasenacliente);
                driver.FindElement(By.CssSelector("button[type='submit']")).Click();

                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                wait.Until(d => d.FindElement(By.PartialLinkText("Hola,")));
                test.Log(Status.Info, "Login como cliente realizado!!");

                
                driver.Navigate().GoToUrl("https://localhost:7113/Juegos/Index");
                driver.FindElement(By.CssSelector("form[method='post'] button.btn-success")).Click();

                var botonComprar = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(text(), 'Comprar ahora!')]")));
                test.Log(Status.Pass, "Paso añadir al carrito exitoso y se ha redirigido al carrito!!");
                TomarCaptura("Compra_Anadir_Exitoso");
                Thread.Sleep(2000); 

             
                botonComprar.Click();

                var mensaje = wait.Until(d => d.FindElement(By.ClassName("alert-success")));
                Assert.IsTrue(mensaje.Text.Contains("Gracias por tu compra"), "No se mostro el mensaje de compra exitosa....");
                test.Log(Status.Pass, "Paso comprar exitoso!!");
                TomarCaptura("Compra_Comprar_Exitoso");
            }
            catch (Exception ex)
            {
                test.Log(Status.Fail, $"La prueba de compra fallo....: {ex.Message}");
                TomarCaptura("Compra_Error");
                Assert.Fail();
            }
        }

       

        private void TomarCaptura(string nombreArchivo)
        {
            try
            {
                var captura = ((ITakesScreenshot)driver).GetScreenshot();
                
                string projectDirectory = Directory.GetParent(TestContext.CurrentContext.TestDirectory).Parent.Parent.FullName;
                string directorio = Path.Combine(projectDirectory, "capturas");
                

                if (!Directory.Exists(directorio))
                {
                    Directory.CreateDirectory(directorio);
                }

                string ruta = Path.Combine(directorio, $"{nombreArchivo}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                captura.SaveAsFile(ruta);
                test.AddScreenCaptureFromPath(ruta);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al tomar captura!: {ex.Message}");
            }
        }
    }
}
