describe('AuthController', function () {
  var $controller, $httpBackend, TokenStore;

  beforeEach(module('schoolApp'));
  beforeEach(inject(function (_$controller_, _$httpBackend_, _TokenStore_) {
    $controller = _$controller_; $httpBackend = _$httpBackend_; TokenStore = _TokenStore_;
    TokenStore.clear();
  }));
  afterEach(function () { TokenStore.clear(); });

  it('login success logs the user in', function () {
    var vm = $controller('AuthController');
    vm.credentials = { email: 's@x.com', password: 'pw1234' };
    $httpBackend.expectPOST('/api/auth/login').respond(200, { token: fakeJwt({ name: 'S', role: 'Student' }) });
    vm.login(); $httpBackend.flush();

    expect(vm.isLoggedIn()).toBe(true);
    expect(vm.role()).toBe('Student');
    expect(vm.error).toBeNull();
  });

  it('login failure shows the server message', function () {
    var vm = $controller('AuthController');
    $httpBackend.expectPOST('/api/auth/login').respond(401, { message: 'Invalid email or password.' });
    vm.login(); $httpBackend.flush();

    expect(vm.isLoggedIn()).toBe(false);
    expect(vm.error).toBe('Invalid email or password.');
  });

  it('register success switches to the login tab with a message', function () {
    var vm = $controller('AuthController');
    vm.mode = 'register';
    $httpBackend.expectPOST('/api/auth/register').respond(201, { message: 'ok' });
    vm.register(); $httpBackend.flush();

    expect(vm.mode).toBe('login');
    expect(vm.message).toContain('Registered');
  });

  it('register failure (duplicate email) shows an error', function () {
    var vm = $controller('AuthController');
    $httpBackend.expectPOST('/api/auth/register').respond(409, { message: 'Email already registered.' });
    vm.register(); $httpBackend.flush();
    expect(vm.error).toBe('Email already registered.');
  });
});
