<%@ Page Title="Voter Directory" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="VoterRegistry.aspx.cs" Inherits="janmatbharat.Admin.VoterRegistry" %>

<asp:Content ID="body" ContentPlaceHolderID="MainContent" runat="server">

    <!-- ══ PAGE HEADER ══ -->
    <div class="adm-page-header">
        <div>
            <h1 class="adm-page-title">Voter Directory</h1>
            <p class="adm-page-subtitle">Manage and verify citizen credentials.</p>
        </div>
    </div>

    <!-- ══ TABLE CARD ══ -->
    <div class="adm-card">
        <asp:Repeater ID="rptVoters" runat="server" OnItemCommand="rptVoters_ItemCommand">
            <HeaderTemplate>
                <table class="adm-table">
                    <thead>
                        <tr>
                            <th>CITIZEN IDENTITY</th>
                            <th>VOTER ID</th>
                            <th>STATUS</th>
                            <th>VOTED FOR</th>
                            <th>ADMINISTRATIVE CONTROLS</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td>
                        <div class="adm-citizen-col">
                            <div class="adm-avatar-circle"><%# Eval("FullName").ToString().Substring(0, 1).ToUpper() %></div>
                            <div>
                                <strong style="color:var(--navy-dk);display:block;"><%# Eval("FullName") %></strong>
                                <span style="font-size:0.76rem;color:#6B7280;"><%# Eval("Email") %></span>
                            </div>
                        </div>
                    </td>
                    <td><span class="adm-chip-grey"><%# Eval("VoterIdNumber") %></span></td>
                    <td>
                        <span class='<%# Eval("Status").ToString() == "Blocked" ? "adm-chip-pink" : "adm-pill-active" %>'>
                            <%# Eval("Status") %>
                        </span>
                    </td>
                    <td>
                        <span class='<%# Eval("VotedFor").ToString() == "Not Voted" ? "" : "adm-pill-party" %>'
                              style='<%# Eval("VotedFor").ToString() == "Not Voted" ? "color:#9CA3AF;font-size:0.82rem;" : "" %>'>
                            <%# Eval("VotedFor") %>
                        </span>
                    </td>
                    <td>
                        <details class="adm-details">
                            <summary class="adm-summary-pill">Manage &#x25BE;</summary>
                            <div class="adm-details-menu">
                                <asp:LinkButton ID="lnkToggleStatus" runat="server" CssClass="adm-menu-item amber"
                                    CommandName="ToggleStatus" CommandArgument='<%# Eval("UserId") %>' CausesValidation="false">
                                    <%# Eval("Status").ToString() == "Active" ? "Block" : "Unblock" %>
                                </asp:LinkButton>
                                <asp:LinkButton ID="lnkDeleteUser" runat="server" CssClass="adm-menu-item red"
                                    CommandName="DeleteUser" CommandArgument='<%# Eval("UserId") %>' CausesValidation="false">
                                    Delete
                                </asp:LinkButton>
                            </div>
                        </details>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>

</asp:Content>
