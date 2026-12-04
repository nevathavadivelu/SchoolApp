describe('CourseService + AuthInterceptor', function () {
  var CourseService, $httpBackend, TokenStore;

  beforeEach(module('schoolApp'));
  beforeEach(inject(function (_CourseService_, _$httpBackend_, _TokenStore_) {
    CourseService = _CourseService_; $httpBackend = _$httpBackend_; TokenStore = _TokenStore_;
    TokenStore.set(fakeJwt({ role: 'Teacher' }));
  }));
  afterEach(function () {
    $httpBackend.verifyNoOutstandingExpectation();
    $httpBackend.verifyNoOutstandingRequest();
    TokenStore.clear();
  });

  it('getAll returns courses on success and sends the Bearer token', function () {
    $httpBackend.expectGET('/api/courses', function (h) {
      return h.Authorization === 'Bearer ' + TokenStore.get();
    }).respond(200, [{ id: 1, title: 'Math', credits: 3 }]);

    var data;
    CourseService.getAll().then(function (r) { data = r.data; });
    $httpBackend.flush();

    expect(data.length).toBe(1);
    expect(data[0].title).toBe('Math');
  });

  it('getAll passes the search term as a query parameter', function () {
    $httpBackend.expectGET('/api/courses?search=ph').respond(200, []);
    CourseService.getAll('ph');
    $httpBackend.flush();
  });

  it('rejects when the API fails (500)', function () {
    $httpBackend.expectGET('/api/courses').respond(500, { message: 'Database error.' });
    var status;
    CourseService.getAll().catch(function (r) { status = r.status; });
    $httpBackend.flush();
    expect(status).toBe(500);
  });

  it('create, update and remove call the correct endpoints', function () {
    $httpBackend.expectPOST('/api/courses', { title: 'New', credits: 2 }).respond(201, { id: 9 });
    $httpBackend.expectPUT('/api/courses/9', { id: 9, title: 'Upd', credits: 2 }).respond(204);
    $httpBackend.expectDELETE('/api/courses/9').respond(204);

    CourseService.create({ title: 'New', credits: 2 });
    CourseService.update({ id: 9, title: 'Upd', credits: 2 });
    CourseService.remove(9);
    $httpBackend.flush();
  });

  it('clears the token when the API answers 401', function () {
    $httpBackend.expectGET('/api/courses').respond(401, {});
    CourseService.getAll().catch(function () {});
    $httpBackend.flush();
    expect(TokenStore.get()).toBeNull();
  });
});
