describe('CourseController', function () {
  var $controller, $httpBackend, $rootScope, $compile, TokenStore;

  beforeEach(module('schoolApp'));
  beforeEach(inject(function (_$controller_, _$httpBackend_, _$rootScope_, _$compile_, _TokenStore_) {
    $controller = _$controller_; $httpBackend = _$httpBackend_;
    $rootScope = _$rootScope_; $compile = _$compile_; TokenStore = _TokenStore_;
  }));
  afterEach(function () { TokenStore.clear(); });

  function create(role) {
    TokenStore.set(fakeJwt({ name: 'U', role: role }));
    return $controller('CourseController');
  }

  // ----- Successful API response -----
  it('loads courses on init (success)', function () {
    $httpBackend.expectGET('/api/courses').respond(200, [{ id: 1, title: 'Math' }, { id: 2, title: 'Art' }]);
    var vm = create('Student');
    $httpBackend.flush();

    expect(vm.courses.length).toBe(2);
    expect(vm.error).toBeNull();
  });

  // ----- Error / failure response -----
  it('sets an error message when loading fails', function () {
    $httpBackend.expectGET('/api/courses').respond(500, { message: 'Database error.' });
    var vm = create('Student');
    $httpBackend.flush();

    expect(vm.courses.length).toBe(0);
    expect(vm.error).toBe('Database error.');
  });

  it('falls back to a default message when the server gives none', function () {
    $httpBackend.expectGET('/api/courses').respond(500);
    var vm = create('Student');
    $httpBackend.flush();
    expect(vm.error).toBe('Failed to load courses.');
  });

  // ----- CRUD as Teacher -----
  it('teacher can create a course and the list reloads', function () {
    $httpBackend.expectGET('/api/courses').respond(200, []);
    var vm = create('Teacher');
    $httpBackend.flush();

    vm.form = { title: 'Chem', credits: 3 };
    $httpBackend.expectPOST('/api/courses', { title: 'Chem', credits: 3 }).respond(201, { id: 5 });
    $httpBackend.expectGET('/api/courses').respond(200, [{ id: 5, title: 'Chem', credits: 3 }]);
    vm.save();
    $httpBackend.flush();

    expect(vm.courses.length).toBe(1);
    expect(vm.form).toEqual({});
  });

  it('teacher can delete a course', function () {
    $httpBackend.expectGET('/api/courses').respond(200, [{ id: 1, title: 'Math' }]);
    var vm = create('Teacher');
    $httpBackend.flush();

    $httpBackend.expectDELETE('/api/courses/1').respond(204);
    $httpBackend.expectGET('/api/courses').respond(200, []);
    vm.remove({ id: 1 });
    $httpBackend.flush();
    expect(vm.courses.length).toBe(0);
  });

  it('student cannot save or delete - no HTTP call is made', function () {
    $httpBackend.expectGET('/api/courses').respond(200, []);
    var vm = create('Student');
    $httpBackend.flush();

    vm.form = { title: 'Hack', credits: 1 };
    vm.save();
    vm.remove({ id: 1 });

    expect(vm.error).toBe('Only teachers can modify courses.');
    $httpBackend.verifyNoOutstandingRequest();   // nothing sent
  });

  // ----- Role-based UI visibility (Student vs Teacher) -----
  describe('role-based UI element visibility', function () {
    var template =
      '<div>' +
      '<button class="edit-btn" ng-if="vm.isTeacher()">Edit</button>' +
      '<button class="delete-btn" ng-if="vm.isTeacher()">Delete</button>' +
      '<form class="course-form" ng-if="vm.isTeacher()"></form>' +
      '</div>';

    function render(role) {
      $httpBackend.expectGET('/api/courses').respond(200, []);
      var scope = $rootScope.$new();
      scope.vm = create(role);
      var el = $compile(template)(scope);
      scope.$digest();
      $httpBackend.flush();
      return el;
    }

    it('Teacher sees edit/delete buttons and the add-course form', function () {
      var el = render('Teacher');
      expect(el.find('button').length).toBe(2);
      expect(el[0].querySelector('.course-form')).not.toBeNull();
    });

    it('Student sees no edit/delete buttons and no add-course form', function () {
      var el = render('Student');
      expect(el.find('button').length).toBe(0);
      expect(el[0].querySelector('.course-form')).toBeNull();
    });
  });
});
