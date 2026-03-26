<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="SMSmanager.index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
<meta http-equiv="Expires" content="0" />
<meta http-equiv="Cache-Control" content="no-cache" />
<meta http-equiv="Pragma" content="no-cache" />
    <title></title>
    <!-- <script type="text/javascript" src="jquery-1.11.3.min.js"></script>  -->
    <script type="text/javascript" src="jquery.min.js"></script>
    <script type="text/javascript" src="plugin_popup.js"></script> 
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);
        
        function def_eventos() {
            $("#tmensaje").width((((screen.width) * 35) / 100));
            $("#tmensaje").height(78);
            otravez();
            $("#gv").attr("style", "border-collapse:collapse;");
            $("[id^='gv_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100%;");
            $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);
            $("[class^='hor']").click(show_excel);
            $("#pan1").attr("style", "width:" + ($("#gv").width() + 25) + "px;height:" + (screen.height - 260) + "px;overflow:auto;");
            $("#pan2").attr("style", "width:" + ($("#gv2").width() + 25) + "px;height:" + (screen.height - 260) + "px;overflow:auto;");
            $("[id^='pop']").hover(po1, po2);
            $("[class^='hor']").contextMenu({ menu: 'myMenu' }, function (action, el, pos) {
                switch (action) {
                    //case "Delete": $("#index").val(el.attr("id").substring(6)); $("#fachada").val($("#fac" + $.trim($(el).children(":eq(0)").text())).attr("alt")); $("#croquis").val($("#cro" + $.trim($(el).children(":eq(0)").text())).attr("alt")); $("#cmd").val("delete"); $("#ids").val($.trim($(el).children(":eq(0)").text())); document.forms[0].submit(); break;
                    case "Delete": $("#cmd").val("delete"); $("#filename").val($.trim($(el).children(":eq(0)").text())); document.forms[0].submit(); break;
                    case "quit": break;
                }
            }
            );
        }

        function otravez() {
            var i;

            i = 0;
            $("#gv tr").each(function () {
                if (i > 0) {
                    $(this).attr("id", "index_" + i);
                    $(this).attr("class", "hor" + i);
                    $(this).children(":first").attr("id", "ver" + i);
                }
                else {
                    $(this).attr("id", "encab0");
                }
                i++;
            }
            );
        }

        function estilo1() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#DBBCF8;cursor:pointer;");
        }

        function estilo2() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
        }

        function po1() {
            var id = $(this).attr("id");
            switch (id) {
                case "pop3": $("#" + id).attr("src", "4b.png"); break;
            }
            $("#" + id).animate({ opacity: 1.0 }, 500);
        }

        function po2() {
            var id = $(this).attr("id");
            switch (id) {
                case "pop3": $("#" + id).attr("src", "4a.png"); break;
            }
            $("#" + id).animate({ opacity: 0.3 }, 500);
            $("#" + id).attr("style", "-ms-filter:'progid:DXImageTransform.Microsoft.Alpha(Opacity=30)';filter: alpha(opacity=30);-moz-opacity:0.3;-khtml-opacity: 0.3;opacity: 0.3;");
        }

        function show_excel() {
            $("#cmd").val("abrir");
            $("#filename").val($.trim($(this).find("div:eq(0)").text()));
            document.forms[0].submit();
        }

        function enviado() {
            //alert($("#htelefonos").val());
            $("#cmd").val("enviar");            
            document.forms[0].submit();
        }


    </script>
    <link rel="stylesheet" type="text/css" href="estilo_popup.css" />
    <style type="text/css">     
        
        body
        {
            font-family:Arial;
            font-size:smaller;
        }
        .menu:hover{cursor:pointer;}

        div .uno {width:35%; }
        div .dos {width:30%; }
        div .tres {width:35%; }
        #fu1 {width:80%;}
    </style>
</head>
<body style="font-family: Arial">
    <form id="form1" runat="server">
        <asp:HiddenField ID="cmd" runat="server" />
        <asp:HiddenField ID="filename" runat="server" />
        <asp:HiddenField ID="htelefonos" runat="server" />
            <center>
   <asp:Label ID="laberror" runat="server" ForeColor="#999999"></asp:Label>
       <table border="1">
       <tr>
           <td width="35%">
               <div class="uno">
                   <asp:Panel ID="pan3" runat="server">                   
                   <asp:Panel ID="pan1" runat="server">
                        <asp:GridView ID="gv" runat="server" GridLines="None" onrowdatabound="data_enlace"></asp:GridView>
                   </asp:Panel>
                   </asp:Panel>
               <asp:FileUpload ID="fu1" runat="server" />
               <asp:Button ID="b2" runat="server" Text="Subir" onclick="b2_Click" />
               </div>
           </td>
           <td width="35%">
               <div class="tres">
                   <asp:Panel ID="pan4" runat="server">                   
                   <asp:Panel ID="pan2" runat="server">
                        <asp:GridView ID="gv2" runat="server" onrowdatabound="data_enlace2"></asp:GridView>
                   </asp:Panel>
                   </asp:Panel>
               </div>
           </td>
           <td width="30%">
               <div class="dos">
               <asp:TextBox ID="tmensaje" runat="server" MaxLength="155" TextMode="MultiLine" style="resize:none;"></asp:TextBox><br />
               <center><button id="b1" name="b1" type="button" onclick="enviado();">Enviar</button></center>
               </div>
           </td>
       </tr>
       </table>

   </center>            

        <ul id="myMenu" class="contextMenu">
            <li class="Delete"><a href="#Delete"><img id="pop3" src="4a.png" border="0" alt="" /></a></li>
		</ul>
    </form>
</body>
</html>

