using AtosEvidenFlags.BLL.Services;

namespace AtosEvidenFlags.MSTests
{
    [TestClass]
    public class EmployeeServiceTest
    {
        private EmployeeManager? _employeeManager;
        private EmployeeService? _employeeService;

        [TestInitialize]
        public void Setup()
        {
         
            _employeeManager = new EmployeeManager();
            _employeeService = new EmployeeService(null, _employeeManager); 
        }

        [TestMethod]
        public async Task GetEmployeeInfoAsync_WithValidId_ReturnsEmployeeDTO()
        {
            var result = await _employeeService!.GetClientInfoAsync(1);

         
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.WerknemerId);
            Assert.AreEqual("John Doe", result.Werknemer);
        }

        [TestMethod]
        public async Task GetEmployeeInfoAsync_WithInvalidId_ThrowsException()
        {
            await Assert.ThrowsExceptionAsync<ArgumentException>(() => _employeeService!.GetClientInfoAsync(99));
        }

        [TestMethod]
        public async Task GetEmployeeInfoAsync_WithNegativeId_ThrowsInvalidOperationException()
        {
            await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _employeeService!.GetClientInfoAsync(-1));
        }

        [TestMethod]
        public async Task GetEmployeeInfoAsync_WithZeroId_ThrowsInvalidOperationException()
        {
            await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _employeeService!.GetClientInfoAsync(0));
        }

        [TestMethod]
        public async Task GetEmployeeInfoAsync_WithNonExistentId_ThrowsArgumentException()
        {
            await Assert.ThrowsExceptionAsync<ArgumentException>(() => _employeeService!.GetClientInfoAsync(999));
        }

        [TestMethod]
        public async Task GetEmployeeInfoAsync_WithValidId_ReturnsCorrectAdminStatus()
        {
            
            var result = await _employeeService!.GetClientInfoAsync(1);

            Assert.IsNotNull(result);
            Assert.IsTrue(result.Admin); // Employee with Id 1 is an admin
        }

        [TestMethod]
        public async Task GetEmployeeInfoAsync_WithValidId_ReturnsCorrectNonAdminStatus()
        {
            var result = await _employeeService!.GetClientInfoAsync(2);

            Assert.IsNotNull(result);
            Assert.IsFalse(result.Admin); // Employee with Id 2 is not an admin
        }
    }
}