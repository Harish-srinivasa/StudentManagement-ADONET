describe("AuthService", function () {

    var AuthService;
    var $httpBackend;

    beforeEach(angular.mock.module("studentApp"));

    beforeEach(angular.mock.inject(
        function (_AuthService_, _$httpBackend_) {

            AuthService = _AuthService_;
            $httpBackend = _$httpBackend_;
        }
    ));

    afterEach(function () {

        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
    });

    // TEST 1: User registration
    it("should register a new user", function () {

        var user = {
            name: "Test Teacher",
            dateOfBirth: "1995-05-10",
            designation: "Teacher",
            email: "teacher@example.com",
            password: "Teacher@123"
        };

        $httpBackend
            .expectPOST("/api/auth/register", user)
            .respond(200, {
                message: "Registration successful"
            });

        AuthService.register(user).then(function (response) {

            expect(response.status).toBe(200);

            expect(response.data.message)
                .toBe("Registration successful");
        });

        $httpBackend.flush();
    });

    // TEST 2: User login
    it("should login and receive a JWT token", function () {

        var credentials = {
            email: "teacher@example.com",
            password: "Teacher@123"
        };

        $httpBackend
            .expectPOST("/api/auth/login", credentials)
            .respond(200, {
                token: "sample-jwt-token",
                role: "Teacher"
            });

        AuthService.login(credentials).then(function (response) {

            expect(response.status).toBe(200);

            expect(response.data.token)
                .toBe("sample-jwt-token");

            expect(response.data.role)
                .toBe("Teacher");
        });

        $httpBackend.flush();
    });

});