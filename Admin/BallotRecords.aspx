<%@ Page Title="Live Vote Center" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="BallotRecords.aspx.cs" Inherits="janmatbharat.Admin.BallotRecords" %>

<asp:Content ID="body" ContentPlaceHolderID="MainContent" runat="server">

    <!-- ══ PAGE HEADER ══ -->
    <div class="adm-page-header">
        <div>
            <h1 class="adm-page-title">Live Vote Center</h1>
            <p class="adm-page-subtitle">Real-time election tracking and consensus analysis.</p>
        </div>
        <!-- Right: total electoral casts -->
        <div class="adm-ballot-stat-box">
            <div class="adm-ballot-num"><asp:Label ID="lblTotalVotes" runat="server" Text="0" /></div>
            <div class="adm-ballot-lbl">TOTAL ELECTORAL CASTS</div>
        </div>
    </div>

    <!-- ══ TWO CARDS GRID ══ -->
    <div class="adm-two-cards-grid">

        <!-- Left Card: Constituency Performance -->
        <div class="adm-card">
            <h2 class="adm-card-title">Constituency Performance</h2>

            <asp:Repeater ID="rptPartyResults" runat="server">
                <ItemTemplate>
                    <div class="adm-party-perf-row">
                        <div class="adm-party-perf-top">
                            <div class="adm-party-perf-left">
                                <span>&#x1F3F3;&#xFE0F;</span>
                                <span><%# Eval("PartyName") %> (<%# Eval("ShortName") %>)</span>
                            </div>
                            <div class="adm-party-perf-right">
                                <strong><%# Eval("Percent", "{0:0.0}") %>%</strong>
                                <span style="color:#6B7280;font-size:0.8rem;margin-left:4px;">(<%# Eval("VoteCount") %> Votes)</span>
                            </div>
                        </div>
                        <div class="adm-progress-bg">
                            <div class="adm-progress-bar" style="width:<%# Eval("Percent") %>%;background:<%# Eval("BarColor") %>;"></div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <!-- Right Card: Live Activity Stream (Ballot ID, ShortName, VotedAt only) -->
        <div class="adm-card">
            <h2 class="adm-card-title">Live Activity Stream</h2>

            <asp:Repeater ID="rptBallotStream" runat="server">
                <ItemTemplate>
                    <div class="adm-stream-row">
                        <div>
                            <strong style="color:var(--navy-dk);display:block;">Ballot #<%# Eval("VoteId") %> &mdash; <%# Eval("ShortName") %></strong>
                            <span style="font-size:0.76rem;color:#6B7280;">&#x1F552; <%# Eval("VotedAt", "{0:dd MMM, hh:mm tt}") %></span>
                        </div>
                        <div style="display:flex;align-items:center;gap:12px;">
                            <span class="adm-chip-plus-one">+1 Vote</span>
                            <span class="adm-chip-verified">VERIFIED</span>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

    </div>

</asp:Content>
