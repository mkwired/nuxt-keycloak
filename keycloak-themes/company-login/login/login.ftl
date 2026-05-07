<#import "template.ftl" as layout>

<@layout.registrationLayout displayMessage=true displayInfo=false; section>
  <#if section = "header">
    ${msg("loginTitle")}
  <#elseif section = "form">

    <div class="company-login-page">
      <div class="company-login-card">
        <div class="company-brand">
          <div class="company-logo">C</div>
          <div>
            <h1>${msg("loginTitle")}</h1>
            <p>${msg("loginSubtitle")}</p>
          </div>
        </div>

        <#if message?has_content>
          <div class="company-alert company-alert-${message.type}">
            ${kcSanitize(message.summary)?no_esc}
          </div>
        </#if>

        <form id="kc-form-login"
              class="company-login-form"
              action="${url.loginAction}"
              method="post">

          <#if !usernameHidden??>
            <div class="company-field">
              <label for="username">
                <#if realm.loginWithEmailAllowed>
                  ${msg("usernameOrEmail")}
                <#else>
                  ${msg("username")}
                </#if>
              </label>

              <input id="username"
                     name="username"
                     type="text"
                     value="${(login.username!'')}"
                     autofocus
                     autocomplete="username" />
            </div>
          </#if>

          <div class="company-field">
            <label for="password">${msg("password")}</label>

            <input id="password"
                   name="password"
                   type="password"
                   autocomplete="current-password" />
          </div>

          <#if realm.rememberMe && !usernameHidden??>
            <label class="company-checkbox">
              <input id="rememberMe"
                     name="rememberMe"
                     type="checkbox"
                     <#if login.rememberMe??>checked</#if> />
              <span>${msg("rememberMe")}</span>
            </label>
          </#if>

          <input type="hidden"
                 id="id-hidden-input"
                 name="credentialId"
                 <#if auth.selectedCredential?has_content>
                   value="${auth.selectedCredential}"
                 </#if> />

          <button class="company-button" type="submit">
            ${msg("doLogIn")}
          </button>

          <#if realm.resetPasswordAllowed>
            <div class="company-links">
              <a href="${url.loginResetCredentialsUrl}">
                ${msg("doForgotPassword")}
              </a>
            </div>
          </#if>
        </form>
      </div>
    </div>

  </#if>
</@layout.registrationLayout>