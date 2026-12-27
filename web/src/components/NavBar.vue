<template>
    <nav class="nav-bar">
        <div class="buttons-wrapper">
            <button class="post-book" @click="moveToListBook">List book</button>
        </div>
    </nav>

</template>
<script setup>
import { ref, reactive, computed } from 'vue';
import router from '../router/index';

const loading = ref(false);
const error = ref(null);

const moveToListBook = async () => {
    loading.value = true;
    try {
    await router.push({
        name: 'list book',
    });
  } catch(err) {
    error.value = err.response?.data?.message || 'failed to move to list book screen';
  } finally {
    loading.value = false;
  }
}
</script>
<style scoped>
.nav-bar {
    display: flex;
    position: absolute;
    flex-direction: row;
    width: 100%;
    top: 0;
    left: 0;
    justify-content: right;
    height: 8dvh;
    background-color: #8F7258;;
}
.buttons-wrapper {
    display: flex;
    align-items: center;
    padding-right: 18px;
}
.post-book {
    height: 50px;
    border-radius: 22px;
    border: none;
    background-color: #0000ff;
    padding: 3px 12px;
    font-size: 14px;
    color: #ffffff;
}
.post-book:hover {
    background-color: #0000dd;
    cursor: pointer;
}
</style>