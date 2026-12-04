angular.module('schoolApp').controller('AuthController', ['AuthService', function (AuthService) {
  var vm = this;
  vm.mode = 'login';
  vm.credentials = {};
  vm.registration = { designation: 'Student' };
  vm.error = null;
  vm.message = null;

  vm.isLoggedIn = AuthService.isLoggedIn;
  vm.role = AuthService.role;
  vm.name = AuthService.name;
  vm.logout = AuthService.logout;

  function msg(res, fallback) { return (res && res.data && res.data.message) || fallback; }

  vm.login = function () {
    vm.error = null; vm.message = null;
    return AuthService.login(vm.credentials).then(
      function () { vm.credentials = {}; },
      function (res) { vm.error = msg(res, 'Login failed.'); });
  };

  vm.register = function () {
    vm.error = null; vm.message = null;
    return AuthService.register(vm.registration).then(
      function () {
        vm.mode = 'login';
        vm.message = 'Registered successfully. Please log in.';
        vm.registration = { designation: 'Student' };
      },
      function (res) { vm.error = msg(res, 'Registration failed.'); });
  };
}]);
