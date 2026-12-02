<%@ Page Title="Control Center" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="janmatbharat.Admin.Dashboard" %>

<asp:Content ID="body" ContentPlaceHolderID="MainContent" runat="server">

    <!-- ══ PAGE HEADER ══ -->
    <div class="adm-page-header">
        <div>
            <h1 class="adm-page-title">Control Center</h1>
            <div class="adm-page-subtitle">
                <span>Governance dashboard for electoral oversight.</span>
                <span class="adm-badge-in">IN</span>
            </div>
            <div style="font-size:0.8rem;color:#6B7280;margin-top:4px;">
                Total Visits: <strong><asp:Label ID="lblTotalVisits" runat="server" Text="0" /></strong>
                &nbsp;|&nbsp;
                Online Users: <strong><asp:Label ID="lblOnlineUsers" runat="server" Text="0" /></strong>
            </div>
        </div>
    </div>

    <!-- ══ 3 STATS CARDS ══ -->
    <div class="adm-stats-grid">

        <!-- Card 1: TOTAL REGISTERED CITIZENS -->
        <div class="adm-stat-card">
            <div class="adm-stat-header">
                <span style="color:#2563EB;">&#x1F465;</span>
                <span>TOTAL REGISTERED CITIZENS</span>
            </div>
            <div class="adm-stat-val"><asp:Label ID="lblTotalVoters" runat="server" Text="0" /></div>
            <div class="adm-stat-footer">
                <span class="text-green">&#x25B2; Growing Base</span>
            </div>
        </div>

        <!-- Card 2: ELECTRONIC BALLOTS CAST -->
        <div class="adm-stat-card">
            <div class="adm-stat-header">
                <span style="color:#EAB308;">&#x2714;</span>
                <span>ELECTRONIC BALLOTS CAST</span>
            </div>
            <div class="adm-stat-val"><asp:Label ID="lblTotalVotes" runat="server" Text="0" /></div>
            <div class="adm-stat-footer">
                <span class="text-blue">Total Recorded</span>
            </div>
        </div>

        <!-- Card 3: TOTAL PARTIES -->
        <div class="adm-stat-card">
            <div class="adm-stat-header">
                <span style="color:#138808;">&#x1F3F3;&#xFE0F;</span>
                <span>TOTAL PARTIES</span>
            </div>
            <div class="adm-stat-val"><asp:Label ID="lblTotalParties" runat="server" Text="0" /></div>
            <div class="adm-stat-footer">
                <span style="color:#6B7280;">Registered Parties</span>
            </div>
        </div>

    </div>

    <!-- ══ TWO CARDS: RECENT REGISTRATIONS + RECENT VOTES ══ -->
    <div class="adm-two-cards-grid">

        <!-- Card 1: Recent Registrations -->
        <div class="adm-card">
            <h2 class="adm-card-title">Recent Registrations</h2>
            <asp:Repeater ID="rptRecentRegistrations" runat="server">
                <HeaderTemplate>
                    <table class="adm-table">
                        <thead>
                            <tr>
                                <th>NAME</th>
                                <th>VOTER ID</th>
                                <th>JOINED AT</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td>
                            <strong style="color:var(--navy-dk);display:block;"><%# Eval("FullName") %></strong>
                            <span style="font-size:0.76rem;color:#6B7280;"><%# Eval("Email") %></span>
                        </td>
                        <td><span class="adm-chip-pink"><%# Eval("VoterIdNumber") %></span></td>
                        <td style="color:#4B5563;"><%# Eval("CreatedAt", "{0:dd MMM, yyyy}") %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </div>

        <!-- Card 2: Recent Votes -->
        <div class="adm-card">
            <h2 class="adm-card-title">Recent Votes</h2>
            <asp:Repeater ID="rptRecentVotes" runat="server">
                <HeaderTemplate>
                    <table class="adm-table">
                        <thead>
                            <tr>
                                <th>PARTY</th>
                                <th>TIMESTAMP</th>
                                <th>STATUS</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td>
                            <strong style="color:var(--navy-dk);display:block;"><%# Eval("PartyName") %></strong>
                        </td>
                        <td style="color:#4B5563;"><%# Eval("VotedAt", "{0:dd MMM, hh:mm tt}") %></td>
                        <td><span class="adm-pill-recorded">Verified</span></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </div>

    </div>

</asp:Content>
