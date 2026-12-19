<script setup lang="ts">
  import { store } from '@/common/store';
</script>

<template>
  <section id="panel-home" role="tabpanel" aria-labelledby="tab-home">
    <article>
      <header>
        <h2>Home</h2>
      </header>
      <template v-if="store.account.isAuthenticated === true">
        <p>Welcome back!</p>
      </template>
      <template v-else>
        <p>Welcome to Anatini!</p>
        <p>Anatini is a discovery hub where you can keep track of creators.</p>
        <p><RouterLink :to="{ name: 'SignIn' }">Sign in</RouterLink> or <RouterLink :to="{ name: 'SignUp' }">create an account</RouterLink> to keep track of your discoveries.</p>
      </template>
    </article>
  </section>
</template>
