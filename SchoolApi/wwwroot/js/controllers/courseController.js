angular.module('schoolApp').controller('CourseController', ['CourseService', 'AuthService', function (CourseService, AuthService) {
  var vm = this;
  vm.courses = [];
  vm.form = {};
  vm.search = '';
  vm.error = null;
  vm.isTeacher = AuthService.isTeacher;

  function fail(fallback) {
    return function (res) { vm.error = (res && res.data && res.data.message) || fallback; };
  }

  vm.load = function () {
    return CourseService.getAll(vm.search).then(function (res) {
      vm.courses = res.data;
      vm.error = null;
    }, fail('Failed to load courses.'));
  };

  vm.reset = function () { vm.form = {}; };
  vm.edit = function (c) { vm.form = angular.copy(c); };

  vm.save = function () {
    if (!vm.isTeacher()) { vm.error = 'Only teachers can modify courses.'; return; }
    var call = vm.form.id ? CourseService.update(vm.form) : CourseService.create(vm.form);
    return call.then(function () { vm.reset(); return vm.load(); }, fail('Save failed.'));
  };

  vm.remove = function (c) {
    if (!vm.isTeacher()) { vm.error = 'Only teachers can modify courses.'; return; }
    return CourseService.remove(c.id).then(function () { return vm.load(); }, fail('Delete failed.'));
  };

  vm.load();
}]);
