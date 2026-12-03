describe("StudentService", function () {

    var StudentService;
    var $httpBackend;

    beforeEach(angular.mock.module("studentApp"));

    beforeEach(angular.mock.inject(
        function (_StudentService_, _$httpBackend_) {

            StudentService = _StudentService_;
            $httpBackend = _$httpBackend_;
        }
    ));

    afterEach(function () {

        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
    });

    // TEST 3: Retrieve students
    it("should retrieve all student records", function () {

        var students = [
            {
                studentId: 1,
                name: "Test Student",
                department: "CSE",
                yearOfStudy: 2
            }
        ];

        $httpBackend
            .expectGET("/api/students")
            .respond(200, students);

        StudentService.getAll().then(function (response) {

            expect(response.status).toBe(200);

            expect(response.data.length).toBe(1);

            expect(response.data[0].name)
                .toBe("Test Student");
        });

        $httpBackend.flush();
    });

    // TEST 4: Create student
    it("should create a new student", function () {

        var student = {
            name: "New Student",
            dateOfBirth: "2005-05-12",
            email: "student@example.com",
            department: "CSE",
            yearOfStudy: 2
        };

        $httpBackend
            .expectPOST("/api/students", student)
            .respond(200, {
                message: "Student created successfully"
            });

        StudentService.create(student).then(function (response) {

            expect(response.status).toBe(200);

            expect(response.data.message)
                .toBe("Student created successfully");
        });

        $httpBackend.flush();
    });

    // TEST 5: Update student
    it("should update an existing student", function () {

        var student = {
            name: "Updated Student",
            dateOfBirth: "2005-05-12",
            email: "student@example.com",
            department: "IT",
            yearOfStudy: 3
        };

        $httpBackend
            .expectPUT("/api/students/1", student)
            .respond(200, {
                message: "Student updated successfully"
            });

        StudentService.update(1, student)
            .then(function (response) {

                expect(response.status).toBe(200);

                expect(response.data.message)
                    .toBe("Student updated successfully");
            });

        $httpBackend.flush();
    });

    // TEST 6: Delete student
    it("should delete an existing student", function () {

        $httpBackend
            .expectDELETE("/api/students/1")
            .respond(200, {
                message: "Student deleted successfully"
            });

        StudentService.remove(1).then(function (response) {

            expect(response.status).toBe(200);

            expect(response.data.message)
                .toBe("Student deleted successfully");
        });

        $httpBackend.flush();
    });

});