module CemsAppModule.ConstantsModule {
    export class ApiEndPonts {
        //static BASEURL: string = "http://localhost:50266";
        // static BASEURL: string = "http://cemsservices.copia21.com";
        //static BASEURL: string = "http://119.81.68.40:82/Services";
        static BASEURL: string = "http://119.81.68.40:81/Services";
        static SURVEYHEADER: string = "/api/Survey";
        static SURVEYHEADERSTATUS: string = "/api/SurveyStatus";
        static SURVEYCONTROLTYPE: string = "/api/SurveyControlType";
        static SURVEYQUESTION: string = "/api/SurveyQuestion";
        static SURVEYQUESTIONANSWER: string = "/api/SurveyQuestionAnswers";
        static STATE: string = "/api/surveystate";
        static SURVEYASSIGNMENT: string = "/api/SurveyAssignment";
        static City: string = "api/District";
        static SURVEYPUBLISH: string = "/api/PublishSurvey";
    }
    export enum ControlNames {
        Label = 1,
        TextBox = 2,
        RadioBox = 3,
        RadioBoxGrid = 4,
        CheckBox = 5,
        CheckBoxGrid = 6,
        DropDown = 7,
        TextBoxMultiLine = 8
    };
    export enum SurveyStatus {
        Created = 1,
        ReadyToAssign = 2,
        Assigned = 3,
        SurveySent = 4,
        Completed = 5,
    }
}
