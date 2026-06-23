module CemsAppModuletakeSurvey.ConstantsModuletakeSurvey {
    export class ApiEndPontstakeSurvey {
        debugger;
         //static BASEURL: string = "http://localhost:50266";
         //static BASEURL: string = "http://cemsservices.copia21.com";
         //static BASEURLtakeSurvey: string = "http://119.81.68.40:82/Services";
         static BASEURLtakeSurvey: string = "http://119.81.68.40:81/Services";
         static SURVEYHEADERtakeSurvey: string = "/api/Survey";
         static SURVEYQUESTIONANSWERtakeSurvey: string = "/api/SurveyQuestionAnswers";
    }
     export enum ControlNamestakeSurvey {
        Label=1,
        TextBox = 2,
        RadioBox = 3,
        RadioBoxGrid = 4,
        CheckBox = 5,
        CheckBoxGrid = 6,
        DropDown = 7,
        TextBoxMultiLine=8
    };
     export enum SurveyStatustakeSurvey {
         Created = 1,
         InProcess = 2,
         Completed = 3,
         Released=4
     }
}
