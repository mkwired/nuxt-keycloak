<template>
  <main class="grid min-h-screen place-items-center px-5 py-10 sm:px-6">
    <section class="grid w-full max-w-5xl overflow-hidden rounded-lg border border-slate-200 bg-white shadow-soft lg:grid-cols-[1.05fr_0.95fr]">
      <div class="flex min-h-[34rem] flex-col justify-between bg-ink p-8 text-white sm:p-10">
        <div class="flex items-center gap-3">
          <span class="grid size-10 place-items-center rounded-md bg-white text-sm font-bold text-ink">
            NK
          </span>
          <span class="text-sm font-medium text-slate-200">Nuxt Keycloak</span>
        </div>

        <div class="max-w-md">
          <p class="text-sm font-medium uppercase tracking-[0.18em] text-teal-200">Secure access</p>
          <h1 class="mt-4 text-4xl font-semibold leading-tight sm:text-5xl">
            Sign in to your workspace
          </h1>
          <p class="mt-5 text-base leading-7 text-slate-300">
            Continue through Keycloak to view the protected Nuxt application and your active session details.
          </p>
        </div>

        <div class="grid gap-3 text-sm text-slate-300 sm:grid-cols-3">
          <div class="rounded-md border border-white/15 bg-white/5 p-3">
            <span class="block text-lg font-semibold text-white">OIDC</span>
            <span>Authorization code flow</span>
          </div>
          <div class="rounded-md border border-white/15 bg-white/5 p-3">
            <span class="block text-lg font-semibold text-white">Nuxt</span>
            <span>Server-side session</span>
          </div>
          <div class="rounded-md border border-white/15 bg-white/5 p-3">
            <span class="block text-lg font-semibold text-white">Keycloak</span>
            <span>Realm-backed identity</span>
          </div>
        </div>
      </div>

      <div class="flex items-center p-8 sm:p-10">
        <div class="w-full">
          <div class="mb-8">
            <p class="text-sm font-semibold text-accent">Authentication required</p>
            <h2 class="mt-2 text-2xl font-semibold text-ink">Welcome back</h2>
            <p class="mt-3 text-sm leading-6 text-muted">
              Use the configured Keycloak realm to continue. Your browser will return here after authentication.
            </p>
          </div>

        <a
          href="/auth/keycloak"
            class="flex w-full items-center justify-center rounded-md bg-brand px-4 py-3 text-sm font-semibold text-white shadow-sm hover:bg-brand-dark focus:outline-none focus:ring-2 focus:ring-brand/40 focus:ring-offset-2"
        >
            Continue with Keycloak
        </a>

          <div class="mt-8 rounded-md border border-slate-200 bg-slate-50 p-4">
            <div class="flex items-center justify-between gap-4">
              <span class="text-sm font-medium text-slate-700">Realm</span>
              <span class="truncate text-sm text-muted">myrealm</span>
            </div>
            <div class="mt-3 flex items-center justify-between gap-4">
              <span class="text-sm font-medium text-slate-700">Client</span>
              <span class="truncate text-sm text-muted">nuxt-client</span>
            </div>
          </div>
        </div>
      </div>
    </section>
  </main>
</template>

<script setup lang="ts">
definePageMeta({
  auth: false
})
</script>
